"""Servicios y bases reales efímeros para Postman/JMeter. No toca BD existentes.

python scripts/test-stack.py --functional --load
python scripts/test-stack.py --serve
Ctrl+C detiene exclusivamente los procesos/contenedores creados por este script.
"""
import argparse
import contextlib
import json
import os
from pathlib import Path
import secrets
import signal
import shutil
import socket
import subprocess
import sys
import time
import urllib.request
import uuid

ROOT = Path(__file__).resolve().parents[1]
SERVICES = [('ms-info','Trackfast.Info.Api'),('ms-auth','Trackfast.Auth.Api'),
            ('ms-entregas','Trackfast.Entregas.Api'),('ms-mapa','Trackfast.Mapa.Api'),('gateway','Trackfast.Gateway')]

def command(name):
    found = shutil.which(name + '.cmd') if os.name == 'nt' else None
    return found or shutil.which(name) or name

def run(args, **kwargs):
    return subprocess.run([str(a) for a in args], cwd=ROOT, check=True, **kwargs)

def json_get(url):
    with urllib.request.urlopen(url, timeout=2) as response:
        return json.load(response)

def wait_for(action, description, processes, attempts=120):
    for _ in range(attempts):
        if any(p.poll() is not None for p in processes):
            raise RuntimeError(f'Un servicio terminó esperando {description}; revise artifacts/stack/*.log')
        try:
            action()
            return
        except Exception:
            time.sleep(0.5)
    raise TimeoutError(f'No inició {description}; revise artifacts/stack/*.log')

def main():
    if hasattr(sys.stdout, 'reconfigure'): sys.stdout.reconfigure(encoding='utf-8')
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--functional',action='store_true')
    parser.add_argument('--load',action='store_true')
    parser.add_argument('--serve',action='store_true')
    parser.add_argument('--skip-build',action='store_true')
    parser.add_argument('--port-base',type=int,default=5080)
    parser.add_argument('--threads',type=int,default=5)
    parser.add_argument('--loops',type=int,default=10)
    parser.add_argument('--ramp',type=int,default=5)
    parser.add_argument('--osrm-url',help='Servidor OSRM real. Sin este argumento se inicia la simulación local.')
    args=parser.parse_args()
    if args.load and not args.functional:
        parser.error('--load necesita --functional para crear sus propios datos de prueba')
    if args.threads < 1 or args.loops < 1 or args.ramp < 1:
        parser.error('threads, loops y ramp deben ser positivos')
    # Evitar detener procesos ajenos por una colisión de puertos.
    for port in range(args.port_base,args.port_base+6):
        with socket.socket() as probe:
            probe.bind(('127.0.0.1',port))
    logs=ROOT/'artifacts/stack'
    logs.mkdir(parents=True,exist_ok=True)
    containers=[]; processes=[]; handles=[]
    password=secrets.token_urlsafe(24)
    jwt=secrets.token_urlsafe(48)
    prefix='trackfast-test-'+uuid.uuid4().hex[:10]

    def launch(argv, name, env=None, cwd=ROOT):
        out=(logs/(name+'.log')).open('w',encoding='utf-8')
        handles.append(out)
        proc=subprocess.Popen([str(a) for a in argv],cwd=cwd,env=env,stdout=out,stderr=subprocess.STDOUT,start_new_session=os.name!='nt')
        processes.append(proc)
        return proc

    def container(image, name, internal, env):
        argv=['docker','run','--detach','--rm','--name',prefix+'-'+name,'-p',f'127.0.0.1::{internal}']
        for key,value in env.items(): argv.extend(['-e',key+'='+value])
        identifier=run(argv+[image],capture_output=True,text=True).stdout.strip()
        containers.append(identifier)
        port=run(['docker','port',identifier,str(internal)],capture_output=True,text=True).stdout.strip().split(':')[-1]
        return identifier,int(port)

    try:
        if not args.skip_build:
            for folder, name in SERVICES:
                run(['dotnet','publish',f'{folder}/src/{name}/{name}.csproj','-c','Release','-o',f'artifacts/publish/{name}','--disable-build-servers'],stdout=subprocess.DEVNULL)
                print('Compilado:',name,flush=True)
        connections={}
        for folder,_ in SERVICES[:3]:
            identifier,port=container('postgres:16-alpine',folder,5432,{'POSTGRES_PASSWORD':password,'POSTGRES_DB':'trackfast'})
            wait_for(lambda: run(['docker','exec',identifier,'pg_isready','-U','postgres'],stdout=subprocess.DEVNULL,stderr=subprocess.DEVNULL),folder,processes)
            connections[folder]=f'Host=127.0.0.1;Port={port};Database=trackfast;Username=postgres;Password={password}'
        _,mongo_port=container('mongo:8.0','mapa',27017,{'MONGO_INITDB_ROOT_USERNAME':'trackfast','MONGO_INITDB_ROOT_PASSWORD':password})
        if args.osrm_url:
            osrm=args.osrm_url
        else:
            launch([command('postman'),'simulation','run','postman/simulations/osrm.sim.yaml','--port',args.port_base+5,'--output','ndjson','--no-history'],'osrm')
            osrm=f'http://127.0.0.1:{args.port_base+5}/osrm/'
            wait_for(lambda: json_get(osrm+'__mode/ok'),'simulación OSRM',processes)
        for index,(folder,name) in enumerate(SERVICES):
            env=os.environ.copy()
            env.update({'ASPNETCORE_ENVIRONMENT':'Testing','DOTNET_ENVIRONMENT':'Testing',
                'ASPNETCORE_URLS':f'http://127.0.0.1:{args.port_base+index}',
                'Jwt__Key':jwt,'Jwt__Issuer':'trackfast','Jwt__Audience':'trackfast-clients',
                'SeedTestingData':'true','Services__Info__BaseUrl':f'http://127.0.0.1:{args.port_base}/',
                'Services__Entregas__BaseUrl':f'http://127.0.0.1:{args.port_base+2}/',
                'Services__Osrm__BaseUrl':osrm,'Mongo__Server':f'127.0.0.1:{mongo_port}',
                'Mongo__Username':'trackfast','Mongo__Password':password,'Mongo__Database':'trackfast_mapa',
                'Logging__LogLevel__Default':'Warning'})
            if folder in connections: env['ConnectionStrings__Postgres']=connections[folder]
            for cluster,offset in [('info',0),('auth',1),('entregas',2),('mapa',3)]:
                env[f'ReverseProxy__Clusters__{cluster}__Destinations__d1__Address']=f'http://127.0.0.1:{args.port_base+offset}/'
            publish=ROOT/f'artifacts/publish/{name}'
            launch(['dotnet',publish/(name+'.dll')],folder,env,cwd=publish)
            wait_for(lambda i=index: json_get(f'http://127.0.0.1:{args.port_base+i}/health'),name,processes)
        wait_for(lambda: json_get(f'http://127.0.0.1:{args.port_base+3}/health/ready'),'MongoDB',processes)
        environment={'name':'Testing efímero','values':[{'key':k,'value':v,'enabled':True} for k,v in {
            'baseUrl':f'http://127.0.0.1:{args.port_base+4}', 'osrmControl':osrm.rstrip('/')}.items()]}
        envfile=logs/'testing.json'
        envfile.write_text(json.dumps(environment),encoding='utf-8')
        print(f'Servicios listos. Gateway: http://127.0.0.1:{args.port_base+4}',flush=True)
        if args.functional:
            if args.osrm_url:
                raise ValueError('La regresión completa incluye fallos simulados; omita --osrm-url. Pruebe el OSRM real con la carpeta de rutas adaptada.')
            with (logs/'postman-run.txt').open('w',encoding='utf-8') as output:
                result=subprocess.run([command('postman'),'collection','run','postman/collections/Trackfast.postman_collection.json',
                    '-e',str(envfile),'--no-report-events','--timeout-request','15000','--bail'],cwd=ROOT,stdout=output,stderr=subprocess.STDOUT)
            print((logs/'postman-run.txt').read_text(encoding='utf-8'),flush=True)
            result.check_returncode()
        if args.load:
            delivery='55555555-5555-5555-5555-555555555555'
            run([sys.executable,'scripts/run-load.py','--port-base',args.port_base,'--delivery',delivery,
                 '--threads',args.threads,'--loops',args.loops,'--ramp',args.ramp])
            run([sys.executable,'scripts/run-load.py','--port-base',args.port_base,'--profile','gps',
                 '--threads',args.threads,'--loops',args.loops,'--ramp',args.ramp])
        if args.serve:
            print('Testing aislado; Ctrl+C para detener. Credenciales sintéticas admin/Admin123! y repartidor/Repartidor123!',flush=True)
            while all(p.poll() is None for p in processes): time.sleep(0.5)
        print('Verificación del stack finalizada.',flush=True)
    finally:
        for proc in reversed(processes):
            if proc.poll() is None:
                # /T limita la limpieza al árbol creado por este proceso.
                if os.name=='nt': subprocess.run(['taskkill','/PID',str(proc.pid),'/T','/F'],stdout=subprocess.DEVNULL,stderr=subprocess.DEVNULL)
                else: os.killpg(proc.pid,signal.SIGTERM)
        for proc in processes:
            with contextlib.suppress(Exception): proc.wait(timeout=10)
        for identifier in containers:
            subprocess.run(['docker','rm','-f',identifier],stdout=subprocess.DEVNULL,stderr=subprocess.DEVNULL)
        for handle in handles: handle.close()

if __name__=='__main__':
    main()
