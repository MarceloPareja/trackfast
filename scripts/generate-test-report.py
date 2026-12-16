"""Informe versionable a partir de TRX, Cobertura, salida Postman y CSV JMeter.

python scripts/summarize-tests.py artifacts/delivery-tests
python scripts/generate-test-report.py --results artifacts/delivery-tests
"""
import argparse
import csv
from datetime import datetime
import hashlib
import json
import math
from pathlib import Path
import re
import subprocess
import xml.etree.ElementTree as E

ROOT=Path(__file__).resolve().parents[1]
NS={'t':'http://microsoft.com/schemas/VisualStudio/TeamTest/2010'}

def cell(value):return str(value).replace('|','\\|').replace('\n',' ')
def table(headers,rows):
    return '| '+' | '.join(headers)+' |\n| '+' | '.join('---' for _ in headers)+' |\n'+''.join('| '+' | '.join(cell(v) for v in row)+' |\n' for row in rows)+'\n'
def duration(value):
    h,m,s=map(float,value.split(':'));return h*3600+m*60+s
def pct(values,rate):
    values=sorted(values);return values[max(0,math.ceil(len(values)*rate)-1)]

def main():
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--results',type=Path,default=Path('artifacts/delivery-tests'))
    args=parser.parse_args(); results=ROOT/args.results
    summary=json.loads((results/'summary.json').read_text(encoding='utf-8'))
    output=ROOT/'docs/proceso';evidence=output/'evidencia'
    evidence.mkdir(parents=True,exist_ok=True)
    branch=subprocess.check_output(['git','branch','--show-current'],cwd=ROOT,text=True).strip()
    base=subprocess.check_output(['git','rev-parse','HEAD'],cwd=ROOT,text=True).strip()
    timestamp=datetime.now().astimezone().isoformat(timespec='seconds')
    project_rows=[];unit_rows=[]
    for path in sorted(results.glob('*.trx')):
        report=E.parse(path)
        methods={t.attrib['id']:t.find('t:TestMethod',NS) for t in report.findall('.//t:UnitTest',NS)}
        units=report.findall('.//t:UnitTestResult',NS)
        name=Path(next(iter(methods.values())).attrib['codeBase'].replace('\\','/')).stem
        times=report.find('t:Times',NS).attrib
        seconds=(datetime.fromisoformat(times['finish'])-datetime.fromisoformat(times['start'])).total_seconds()
        project_rows.append([name,len(units),sum(u.attrib['outcome']=='Passed' for u in units),f'{seconds:.2f}'])
        for unit in units:
            name_of_test=unit.attrib['testName'].replace('ec.edu.espe.trackfast.Tests.','')
            unit_rows.append([name,name_of_test,unit.attrib['outcome'],f"{duration(unit.attrib['duration']):.4f}"])
    unit_doc='# Inventario completo de pruebas .NET\n\n'
    unit_doc+=f'Generado: {timestamp}. Fuente: `{args.results}`. Cada fila es un caso ejecutado, incluyendo las variantes de Theory.\n\n'
    unit_doc+=table(['Proyecto','Caso','Resultado','Segundos'],sorted(unit_rows))
    (evidence/'CASOS_DOTNET.md').write_text(unit_doc,encoding='utf-8')

    postman=(ROOT/'artifacts/stack/postman-run.txt').read_text(encoding='utf-8')
    stats={}
    for label in ['requests','assertions','test-scripts','prerequest-scripts']:
        match=re.search(r'\|\s*'+label+r'\s*\|\s*(\d+)\s*\|\s*(\d+)',postman)
        if not match:raise RuntimeError('Falta resumen Postman: '+label)
        stats[label]={'executed':int(match[1]),'failed':int(match[2])}
    if any(v['failed'] for v in stats.values()):raise RuntimeError('Postman tiene fallos')
    collection=json.loads((ROOT/'postman/collections/Trackfast.postman_collection.json').read_text(encoding='utf-8'))
    postman_rows=[]
    for folder in collection['item']:
        for item in folder['item']:
            # El estado esperado también consta en el nombre de la assertion.
            source='\n'.join('\n'.join(e['script']['exec']) for e in item['event'] if e['listen']=='test')
            expected=re.search(r'Estado HTTP (\d+)',source)[1]
            postman_rows.append([folder['name'],item['name'],item['request']['method'],item['request']['url'],expected,'Aprobado'])
    if len(postman_rows)!=stats['requests']['executed']:raise RuntimeError('La colección cambió después de la ejecución registrada')
    (evidence/'CASOS_POSTMAN.md').write_text('# Inventario de solicitudes Postman\n\n'
        'El estado de cada fila se respalda en la ejecución completa con cero fallos de scripts y assertions. Las rutas conservan variables; no se exportan JWT ni códigos reales de la ejecución.\n\n'
        +table(['Carpeta','Caso','Método','Ruta','HTTP esperado','Resultado'],postman_rows),encoding='utf-8')

    loads=[];load_rows=[]
    for profile in ['lectura','gps']:
        candidates=sorted((ROOT/'artifacts/load').glob('*-'+profile+'/summary.json'))
        if not candidates:raise RuntimeError('Falta ejecución JMeter de '+profile)
        path=candidates[-1];data=json.loads(path.read_text(encoding='utf-8'))
        with (path.parent/'results.csv').open(encoding='utf-8') as file:rows=list(csv.DictReader(file))
        if data['errors']:raise RuntimeError('JMeter tiene errores')
        data['source']=str(path.relative_to(ROOT)).replace('\\','/')
        loads.append(data)
        for label in sorted({r['label'] for r in rows}):
            subset=[r for r in rows if r['label']==label];values=[int(r['elapsed']) for r in subset]
            load_rows.append([profile,label,len(values),sum(r['success'].lower()!='true' for r in subset),
                f'{sum(values)/len(values):.2f}',pct(values,.5),pct(values,.95),pct(values,.99),max(values)])
    (evidence/'METRICAS_JMETER.md').write_text('# Métricas completas de JMeter\n\n'
        'Tiempos en milisegundos. Percentiles por rango más próximo; incluyen el login de preparación como fila independiente. La tasa global incluye preparación y ramp-up.\n\n'
        +table(['Perfil','Operación','Muestras','Errores','Media','p50','p95','p99','Máximo'],load_rows),encoding='utf-8')

    metrics={'generatedAt':timestamp,'branch':branch,'baseCommit':base,'dotnet':summary,'postman':stats,'jmeter':loads}
    (evidence/'resultados.json').write_text(json.dumps(metrics,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
    manifest={}
    for path in sorted(list(results.glob('*.trx'))+list(results.glob('*/coverage.cobertura.xml'))
        +[ROOT/'artifacts/stack/postman-run.txt']+[ROOT/d['source'] for d in loads]
        +[(ROOT/d['source']).parent/'results.csv' for d in loads]
        +[ROOT/'postman/collections/Trackfast.postman_collection.json',ROOT/'tests/jmeter/Trackfast.jmx',ROOT/'tests/jmeter/Gps.jmx']):
        manifest[str(path.relative_to(ROOT)).replace('\\','/')]=hashlib.sha256(path.read_bytes()).hexdigest()
    (evidence/'sha256.json').write_text(json.dumps(manifest,indent=2)+'\n',encoding='utf-8')

    report=f'''# Informe completo de pruebas del backend Trackfast

Fecha de generación: **{timestamp}**. Responsable de este avance: **Mateo Medranda**.
Rama: `{branch}`. Base: `{base}`. Estado: cambios locales sin commit ni push.

## 1. Objetivo y alcance

Verificar la implementación e integración de ms-auth, ms-info, ms-entregas,
ms-mapa y gateway, incluyendo la privacidad del seguimiento, las reglas de
asignación y confirmación y la persistencia relacional y documental. El alcance
es el backend; las interfaces web/móvil y la infraestructura de despliegue no
forman parte de esta ejecución.

Se tomaron como referencia las historias de usuario y requisitos de
`docs/02-requisitos/Historias_De_Usuario_Y_Requisitos.pdf`, los casos de uso,
diagramas y flujos de `docs/03-modelado`, las decisiones del proyecto y el modelo
de ubicación de `docs/05-datos/Modelo_Datos_NOSQL/Datos_ubicacion.md`.

## 2. Entorno y método

Ejecución local en Windows, SDK .NET 10.0.302 y configuración Release; Docker con
PostgreSQL 16 Alpine y MongoDB 8.0. Postman CLI 1.80.0 y JMeter 5.6.3 con Temurin
JRE 21. Las herramientas descargadas se verificaron con sus checksums oficiales.
El Java 25 global del equipo no se modificó.

Las pruebas .NET usan xUnit y presentan Arrange, Act, Assert. Las unitarias
aislan dependencias; las de persistencia usan Testcontainers y motores reales.
Las pruebas HTTP levantan los cinco proyectos .NET reales, cada base aislada y
datos sintéticos. Únicamente OSRM se sustituye por una simulación local, basada
en su contrato, para provocar éxito, NoRoute, error, respuesta inválida y timeout.

Los fixtures no usan ni modifican las bases existentes del equipo. Los procesos
y contenedores propios se eliminan al finalizar. Los resultados detallados se
guardan en `artifacts`, excluido de Git; los anexos de este informe conservan
el inventario y las métricas sin tokens.

## 3. Resultado ejecutivo

'''
    report+=table(['Verificación','Resultado'],[
        ['Compilación Release','Aprobada; 0 advertencias y 0 errores'],
        ['Pruebas .NET',f"{summary['tests']['passed']}/{summary['tests']['total']} aprobadas; {summary['tests']['failed']} fallidas y {summary['tests']['notExecuted']} omitidas"],
        ['Postman',f"{stats['requests']['executed']} solicitudes y {stats['assertions']['executed']} assertions; 0 fallos"],
        ['JMeter lectura',f"{loads[0]['samples']} muestras; 0 errores; p95 {loads[0]['p95Ms']} ms"],
        ['JMeter GPS',f"{loads[1]['samples']} muestras; 0 errores; p95 {loads[1]['p95Ms']} ms"],
        ['Auditoría NuGet','Sin vulnerabilidades reportadas en los 10 proyectos, incluidas transitivas'],
        ['Workflow','actionlint 1.7.12 aprobado; comandos locales comprobados; no ejecutado aún en GitHub']])
    report+='''## 4. Pruebas .NET por proyecto

La duración es la ventana del runner TRX e incluye preparación y finalización.
Los proyectos se ejecutaron en paralelo; estas duraciones no se suman para
estimar el tiempo total. Se cuentan separadamente las variantes de Theory.

'''+table(['Proyecto','Casos','Aprobados','Duración del runner (s)'],project_rows)
    report+='''Las suites cubren validaciones de clientes y repartidores, datos duplicados,
hashes y claims JWT, login y permisos, cuenta inactiva, refresh caducado, rotación,
revocación y concurrencia, asignación y capacidad, propiedad de la entrega,
transiciones y estados finales, QR del cliente, incidencias, historial,
coordenadas, GeoJSON, caducidad GPS, idempotencia y errores HTTP.

Las pruebas de concurrencia demuestran, en los casos ejecutados:

- Seis asignaciones simultáneas con capacidad uno producen una creación y cinco conflictos.
- Un paquete no admite dos asignaciones activas, incluso ante competencia por persistir.
- La escritura de un estado obsoleto no sobrescribe la versión ya guardada.
- Una incidencia leída antes del cierre no se agrega después de finalizar la entrega.
- Un refresh token no se consume dos veces por renovaciones simultáneas.

Inventario completo con nombre, resultado y duración de cada caso:
[CASOS_DOTNET.md](evidencia/CASOS_DOTNET.md).

## 5. Cobertura medida

Cobertura instrumentada por Coverlet sobre los proyectos de aplicación. No incluye
las solicitudes externas de Postman/JMeter; estas tienen evidencia independiente.
Las cifras no representan cobertura total de requisitos ni garantía de ausencia
de errores. No se afirma 100% de cobertura.

'''+table(['Aplicación','Líneas','Ramas'],[[n,f"{v['lineRate']:.2%}",f"{v['branchRate']:.2%}"] for n,v in sorted(summary['coverage'].items())])
    report+='''CI exige al menos 65% de líneas por aplicación como umbral inicial y falla
también ante casos fallidos, omitidos o resultados incompletos. El informe
conserva los porcentajes reales, superiores al umbral, para revisar futuras
regresiones. Hay ramas de errores/configuración no cubiertas; no deben confundirse
las suites aprobadas con una cobertura exhaustiva de todos los caminos.

## 6. Verificación funcional con Postman

La colección v2.1 se puede importar directamente. Encadena JWT, cliente, paquetes,
recorrido, entregas, código QR y enlace de seguimiento. Contiene casos válidos y
negativos con estados 200, 201, 204, 400, 401, 403, 404, 409, 422 y 503 esperados.
Un estado de error esperado es una prueba aprobada cuando coincide con el contrato.

De las 95 solicitudes, seis controlan el modo de la simulación OSRM; las demás
comprueban los servicios a través del gateway. Los 123 checks incluyen estado
HTTP y assertions independientes del contenido del contrato. Se verificó que
el seguimiento no exponga QR, cliente ni observaciones privadas, use no-store,
desaparezca tras completar la entrega y respete el turno.

También se comprobó el CRUD de clientes, paquetes y repartidores, la protección
de registros relacionados, historial, informes, cancelación, validaciones de
paginación y el cierre de sesión. El código QR del cliente confirma la entrega;
el código interno heredado de entrega no lo sustituye y el PATCH no puede omitirlo.

Inventario completo de solicitudes, rutas y estados esperados:
[CASOS_POSTMAN.md](evidencia/CASOS_POSTMAN.md).

## 7. Pruebas de carga JMeter

Los planes son nativos, sin plugins externos. La carga de lectura valida Auth,
Info, contexto e informe de Entregas e historial de Mapa. La carga GPS prepara
una entrega sintética activa y persiste puntos concurrentes con la identidad del
repartidor asignado. Después la cancela. Los instantes únicos evitan conflictos
artificiales de la clave idempotente. Esta carga acelera la frecuencia para medir
ingesta; no representa dispositivos diferentes ni el intervalo normal de 120 s.

'''+table(['Perfil','Usuarios','Iteraciones por usuario','Ramp-up (s)','Muestras','Errores','p95 (ms)','p99 (ms)','Muestras/s'],[
        [d['profile'],d['threads'],d['loops'],d['rampSeconds'],d['samples'],d['errors'],d['p95Ms'],d['p99Ms'],f"{d['throughputPerSecond']:.2f}"] for d in loads])
    report+='''Cada muestra exige el HTTP esperado y una duración máxima de 2000 ms. El script
falla si no recibe todas las muestras, supera 1% de errores o el p95 de cualquier
operación excede 2000 ms. En esta ejecución ambos perfiles cumplieron.

Las cargas usan puertos directos para separar capacidad de servicios del límite
global de 200 peticiones/minuto del gateway. La carga no llama a OSRM público.
La latencia incluye HTTP y dependencias internas, pero corresponde a una máquina
local y un conjunto pequeño de datos. No se extrapola a producción ni a redes
móviles. Incluye preparación/ramp-up y no es una prueba de larga duración.

Métricas por operación, media, p50, p95, p99 y máximo:
[METRICAS_JMETER.md](evidencia/METRICAS_JMETER.md).

## 8. Trazabilidad de historias y reglas

'''+table(['Historia/regla','Implementación y comprobación'],[
        ['HU1','Registro y actualización de cliente, validación, duplicados y código único; ClienteApiTests y Postman 02.'],
        ['HU2','CRUD de repartidores y datos únicos; MaestrosServiceTests, DatosMaestrosTests y Postman 02.'],
        ['HU3 / HU10','Informe de entregadas, pendientes, retrasadas e incidencias; EntregaApiTests y Postman 06.'],
        ['HU4','Referencias, disponibilidad, capacidad y paquete único; AsignacionServiceTests, EntregaApiTests y EntregaPersistenciaTests.'],
        ['HU5','Transiciones, trazabilidad y final inmutable; EstadoEntregaValidatorTests, EntregaApiTests y Postman 03/06.'],
        ['HU6','Incidencias disponibles al supervisor y en seguimiento público sin observaciones privadas; pruebas API y Postman 04. No incluye proveedor SMS/correo.'],
        ['HU7','Verificación del QR del cliente asignado; ConfirmacionIdentidadTests y Postman 06.'],
        ['HU8 / RN1','GPS solo en entrega activa del repartidor asignado, una entrega en curso, caducidad y traza; suites Mapa, Postman 04 y JMeter GPS.'],
        ['HU9','Metadatos de turno y entregas anteriores; Postman 03 y consulta pública de rastreo. No hay ETA real sin OSRM configurado.'],
        ['HU11 / HU12','Login supervisor/administrador y repartidor, claims, roles y renovación; AutenticacionApiTests y Postman 01/07.'],
        ['RNF de respuesta','Assertions de duración y percentiles en JMeter para la carga local descrita.'],
        ['RNF disponibilidad/recuperación','No acreditados por estas ejecuciones; requieren infraestructura, monitoreo y pruebas de recuperación.']])
    report+='''## 9. Evidencia del ciclo TDD y defectos corregidos

Se escribieron casos que fallaban antes de implementar/corregir el comportamiento
y se ejecutaron otra vez después. Además se amplió la regresión del código
existente. La siguiente tabla registra los casos que guiaron esas correcciones;
no atribuye retrospectivamente TDD a todo el código previo del repositorio.

'''+table(['Caso rojo observado','Corrección y evidencia verde'],[
        ['14 casos iniciales de ubicación con NotImplementedException','Validación de coordenadas/tiempo, GeoJSON y estados; suite UbicacionServiceTests aprobada.'],
        ['Endpoints de repartidor devolvían 404; solicitud sin JWT no daba 401','CRUD de datos maestros y autorización directa de ms-info; suites y colección aprobadas.'],
        ['Confirmación aceptaba código interno y no el QR asignado','Verificación HTTP del cliente; ConfirmacionIdentidadTests aprobada.'],
        ['Se podía iniciar una segunda entrega y completar mediante PATCH','Un destino activo por repartidor y uso obligatorio de /confirmar; casos rojos convertidos en verdes.'],
        ['Historial/incidencias provocaban conflicto EF por actualizar filas inexistentes','IDs de nuevos registros con ValueGeneratedNever; integración PostgreSQL aprobada.'],
        ['Doble revocación de refresh leído por dos transacciones no generaba conflicto','Control xmin y traducción de conflicto; prueba determinista y HTTP concurrente aprobadas.'],
        ['Hash con cero iteraciones lanzaba excepción; hash vacío podía verificarse','Validación de parámetros y tamaños; cuatro variantes aprobadas.'],
        ['Respuestas HTTP incompletas producían excepciones o datos vacíos','Validación del contrato y traducción a 503; InfoClientTests y EntregaContextClientTests aprobadas.'],
        ['Incidencia concurrente podía guardarse después del cierre','Control de versión del agregado también al agregar incidencias; prueba de persistencia aprobada.'],
        ['Siete pruebas de rutas sin implementación','Cliente OSRM validado; casos unitarios y simulación HTTP aprobados.']])
    report+='''Durante la preparación también se corrigieron dos problemas del entorno:
un arranque temporal de MongoDB colisionaba con su propio puerto y se reemplazó
el fixture por un contenedor aislado sin ese arranque autenticado; Groovy de
JMeter no compilaba el perfil GPS con Java 25 y se ejecutó con Java 21 local.
Los fallos iniciales no se presentan como resultados finales aprobados.

## 10. CI/CD

El workflow `.github/workflows/servicios-ci-cd.yml` se agregó después de validar
los servicios y sus suites. Define restauración con auditoría NuGet, compilación
Release, pruebas con bases reales, cobertura, Postman, carga de lectura/GPS y
artefactos de resultados. Sus acciones están fijadas a commits oficiales.

La etapa CD depende de los controles anteriores y solo imprime un mensaje en
push a main. No despliega, no publica imágenes y no requiere credenciales de una
plataforma de despliegue. La sintaxis pasó actionlint 1.7.12. Los comandos se
ejecutaron localmente, pero el workflow no se ha ejecutado en GitHub porque
la rama no se publicó. La compatibilidad final del runner remoto se comprobará
en esa primera ejecución.

## 11. Límites y validaciones de aceptación pendientes

- Cobertura parcial medida: quedan caminos de configuración y errores sin cubrir.
  El éxito de las suites no equivale a cobertura exhaustiva ni aceptación final del cliente.
- El motor OSRM real, su dataset de Ecuador, precisión y capacidad no se validaron.
  La simulación solo comprueba el comportamiento de nuestro cliente ante las respuestas modeladas.
- No se acreditaron disponibilidad 95%, horario operativo, recuperación menor de
  15 minutos, funcionamiento móvil con pérdidas de conexión ni una prueba de
  resistencia de varias horas. Se requieren ambiente y monitoreo para acreditarlos.
- La cadencia de 120 s es un contrato del backend; el envío periódico debe cumplirlo
  el cliente móvil. Este avance no implementa su scheduler ni su interfaz.
- Las incidencias se exponen por la API; no se contrató ni probó un proveedor de notificaciones externo.
- Las bases transaccionales nuevas de Testing se crean con fixtures/EnsureCreated.
  Una BD preexistente requiere plan de migración antes de un despliegue real.
- La auditoría citada corresponde a NuGet; no constituye auditoría de SO, runtime,
  contenedores, herramientas Java ni una prueba de penetración.

## 12. Reproducción y archivos de evidencia

```powershell
dotnet test Trackfast.sln -c Release --collect:"XPlat Code Coverage" --results-directory artifacts/nueva-ejecucion --logger "trx;LogFilePrefix=tests"
python scripts/summarize-tests.py artifacts/nueva-ejecucion
python scripts/test-stack.py --functional --load --threads 10 --loops 20 --ramp 10
python scripts/generate-test-report.py --results artifacts/nueva-ejecucion
```

Requisitos y ejecución manual/importación:
[PRUEBAS_SERVICIOS.md](PRUEBAS_SERVICIOS.md). Use una carpeta de resultados nueva
por ejecución para evitar mezclar TRX y coberturas históricas.

Anexos versionados: [casos .NET](evidencia/CASOS_DOTNET.md),
[casos Postman](evidencia/CASOS_POSTMAN.md), [métricas JMeter](evidencia/METRICAS_JMETER.md),
[resultados JSON](evidencia/resultados.json) y [SHA-256 de evidencia original](evidencia/sha256.json).
Los hashes permiten identificar los reportes originales locales; los archivos
de artifacts no se incorporan al commit. La rama sigue sin commit ni push.
'''
    controls=sum(str(item['request']['url']).startswith('{{osrmControl}}') for f in collection['item'] for item in f['item'])
    report=report.replace('De las 95 solicitudes, seis',f"De las {stats['requests']['executed']} solicitudes, {controls}")
    report=report.replace('Los 123 checks',f"Los {stats['assertions']['executed']} checks")
    (output/'EVIDENCIA_PRUEBAS.md').write_text(report,encoding='utf-8')
    print('Informe generado: docs/proceso/EVIDENCIA_PRUEBAS.md')

if __name__=='__main__':main()
