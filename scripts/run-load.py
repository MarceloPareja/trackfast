"""Descarga JMeter oficial, verifica SHA-512 y falla si se incumple el umbral."""
import argparse
import csv
import hashlib
import json
import math
import os
from pathlib import Path
import shutil
import re
import subprocess
import time
import urllib.request
import zipfile

ROOT=Path(__file__).resolve().parents[1]
VERSION='5.6.3'
URL=f'https://downloads.apache.org/jmeter/binaries/apache-jmeter-{VERSION}.zip'

def install():
    tools=ROOT/'artifacts/tools'; tools.mkdir(parents=True,exist_ok=True)
    home=tools/f'apache-jmeter-{VERSION}'
    jar=home/'bin/ApacheJMeter.jar'
    if jar.exists(): return jar
    archive=tools/'jmeter.zip'
    print('Descargando JMeter oficial y verificando SHA-512...',flush=True)
    urllib.request.urlretrieve(URL,archive)
    with urllib.request.urlopen(URL+'.sha512',timeout=30) as response:
        expected=response.read().decode().split()[0]
    digest=hashlib.sha512(archive.read_bytes()).hexdigest()
    if digest.lower()!=expected.lower(): raise RuntimeError('SHA-512 de JMeter no coincide; archivo rechazado')
    with zipfile.ZipFile(archive) as package:
        for member in package.infolist():
            target=(tools/member.filename).resolve()
            if tools.resolve() not in target.parents: raise RuntimeError('Ruta fuera de tools en el ZIP')
        package.extractall(tools)
    archive.unlink()
    return jar

def percentile(values,p):
    values=sorted(values)
    return values[max(0,math.ceil(len(values)*p)-1)]

def main():
    p=argparse.ArgumentParser(description=__doc__)
    p.add_argument('--port-base',type=int,default=5080)
    p.add_argument('--delivery',default='55555555-5555-5555-5555-555555555555')
    p.add_argument('--threads',type=int,default=5)
    p.add_argument('--loops',type=int,default=10)
    p.add_argument('--ramp',type=int,default=5)
    p.add_argument('--p95-ms',type=int,default=2000)
    p.add_argument('--max-error-rate',type=float,default=0.01)
    p.add_argument('--profile',choices=['lectura','gps'],default='lectura')
    args=p.parse_args()
    if args.threads<1 or args.loops<1 or args.ramp<1: p.error('threads, loops y ramp deben ser positivos')
    jar=install()
    local_java=next((ROOT/'artifacts/tools/java21').glob('*/bin/java.exe'),None) if os.name=='nt' else None
    java_home=os.environ.get('JMETER_JAVA_HOME') or (str(local_java.parent.parent) if local_java else os.environ.get('JAVA_HOME'))
    java=str(Path(java_home)/'bin'/('java.exe' if os.name=='nt' else 'java')) if java_home else 'java'
    version=subprocess.run([java,'-version'],capture_output=True,text=True,check=True,timeout=30)
    match=re.search(r'version "(\d+)',version.stderr+version.stdout)
    if not match or int(match.group(1)) not in (17,21):
        raise RuntimeError('Los scripts Groovy de JMeter 5.6.3 requieren Java 17 o 21. Configure JMETER_JAVA_HOME sin cambiar el Java global.')
    folder=ROOT/'artifacts/load'/(time.strftime('%Y%m%d-%H%M%S')+'-'+args.profile)
    folder.mkdir(parents=True,exist_ok=False)
    fixture=None
    def request(method,path,body,token=None):
        req=urllib.request.Request(f'http://127.0.0.1:{args.port_base+4}'+path,
            data=json.dumps(body).encode(),method=method,headers={'Content-Type':'application/json',**({'Authorization':'Bearer '+token} if token else {})})
        with urllib.request.urlopen(req,timeout=15) as response: return json.load(response)
    if args.profile=='gps':
        admin=request('POST','/api/autenticacion/iniciar-sesion',{'usuario':'admin','clave':'Admin123!'})['accessToken']
        route=request('POST','/api/entregas/recorridos',{'idRepartidorRef':'20000000-0000-4000-8000-000000000001'},admin)
        delivery=request('POST','/api/entregas',{'idRecorrido':route['id'],'idPaqueteRef':'40000000-0000-4000-8000-000000000001'},admin)
        args.delivery=delivery['id'];fixture=(args.delivery,admin)
        request('PATCH',f'/api/entregas/{args.delivery}/estado',{'estado':'En progreso'},admin)
    plan='Gps.jmx' if args.profile=='gps' else 'Trackfast.jmx'
    command=[java,'-jar',str(jar),'-n','-t',str(ROOT/'tests/jmeter'/plan),'-l',str(folder/'results.csv'),
             '-j',str(folder/'jmeter.log'),'-e','-o',str(folder/'dashboard'),
             f'-Jthreads={args.threads}',f'-Jloops={args.loops}',f'-Jramp={args.ramp}',f'-JdeliveryId={args.delivery}',
             '-Jjmeter.save.saveservice.output_format=csv','-Jjmeter.save.saveservice.print_field_names=true']
    for name,offset in [('infoPort',0),('authPort',1),('deliveriesPort',2),('mapPort',3)]: command.append(f'-J{name}={args.port_base+offset}')
    try: subprocess.run(command,cwd=jar.parent,check=True)
    finally:
        if fixture: request('PATCH',f'/api/entregas/{fixture[0]}/estado',{'estado':'Cancelada'},fixture[1])
    with (folder/'results.csv').open(encoding='utf-8') as stream: rows=list(csv.DictReader(stream))
    expected=1+(1 if args.profile=='gps' else 5)*args.threads*args.loops
    if len(rows)!=expected: raise RuntimeError(f'Prueba incompleta: {len(rows)} muestras, se esperaban {expected}')
    elapsed=[int(row['elapsed']) for row in rows]
    errors=sum(row['success'].lower()!='true' for row in rows)
    labels={}
    for label in sorted({r['label'] for r in rows}):
        subset=[r for r in rows if r['label']==label]
        labels[label]={'samples':len(subset),'errors':sum(r['success'].lower()!='true' for r in subset),
                       'p95Ms':percentile([int(r['elapsed']) for r in subset],0.95)}
    duration=(max(int(r['timeStamp'])+int(r['elapsed']) for r in rows)-min(int(r['timeStamp']) for r in rows))/1000
    summary={'profile':args.profile,'threads':args.threads,'loops':args.loops,'rampSeconds':args.ramp,'samples':len(rows),'errors':errors,
             'errorRate':errors/len(rows),'p95Ms':percentile(elapsed,.95),'p99Ms':percentile(elapsed,.99),
             'throughputPerSecond':len(rows)/duration,'labels':labels,
             'thresholds':{'p95Ms':args.p95_ms,'maxErrorRate':args.max_error_rate}}
    (folder/'summary.json').write_text(json.dumps(summary,indent=2),encoding='utf-8')
    print(json.dumps(summary,indent=2),flush=True)
    if summary['errorRate']>args.max_error_rate or any(r['p95Ms']>args.p95_ms for r in labels.values()):
        raise SystemExit('Umbral de carga incumplido; revisar CSV y dashboard')

if __name__=='__main__': main()
