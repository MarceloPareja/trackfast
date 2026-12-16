"""Genera la colección v2.1 importable. Ejecutar después de cambiar sus casos."""
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
items = []
folder = None

def group(name):
    global folder
    folder = {'name': name, 'item': []}
    items.append(folder)

def req(name, method, path, status=200, body=None, token='adminToken', tests='', pre='', base='{{baseUrl}}'):
    test = f"// Assert\npm.test('Estado HTTP {status}', () => pm.expect(pm.response.code, pm.response.text()).to.eql({status}));\n"
    if tests: test += "pm.test('Contrato y resultados', () => {\n"+tests+"\n});\n"
    entry = {'name': name, 'request': {'method': method, 'header': [], 'url': base + path,
        'auth': {'type': 'noauth'} if token is None else {'type': 'bearer', 'bearer': [{'key':'token','value':'{{'+token+'}}','type':'string'}]}},
        'event': [{'listen':'test','script':{'type':'text/javascript','exec':test.splitlines()}}]}
    if body is not None:
        entry['request']['header'] = [{'key':'Content-Type','value':'application/json'}]
        entry['request']['body'] = {'mode':'raw','raw':json.dumps(body), 'options':{'raw':{'language':'json'}}}
    if pre:
        entry['event'].insert(0, {'listen':'prerequest','script':{'type':'text/javascript','exec':pre.splitlines()}})
    folder['item'].append(entry)

def save_id(variable):
    return "pm.collectionVariables.set('"+variable+"', pm.response.json().id);"

group('01 - Autenticación y permisos')
req('Sin JWT - información', 'GET', '/api/informacion/clientes', 401, token=None)
req('JWT malformado', 'GET', '/api/informacion/clientes', 401, token='invalidToken')
req('Login incorrecto', 'POST', '/api/autenticacion/iniciar-sesion', 401, {'usuario':'admin','clave':'incorrecta'}, None)
for user, password, prefix in [('admin','Admin123!','admin'), ('repartidor','Repartidor123!','courier')]:
    req('Login '+user, 'POST', '/api/autenticacion/iniciar-sesion', 200, {'usuario':user,'clave':password}, None,
        "const t=pm.response.json(); pm.expect(t.accessToken).to.be.a('string'); pm.expect(t.refreshToken).to.be.a('string'); "
        f"pm.collectionVariables.set('{prefix}Token',t.accessToken); pm.collectionVariables.set('{prefix}Refresh',t.refreshToken);")
req('Validar sesión', 'POST', '/api/autenticacion/validar', body={}, tests="pm.expect(pm.response.json().valido).to.eql(true);")
req('Cuentas administrador', 'GET', '/api/autenticacion/cuentas', tests="const a=pm.response.json(); pm.expect(a.length).to.be.above(0); pm.collectionVariables.set('accountId',a[0].id); pm.expect(JSON.stringify(a)).not.to.include('hashClave');")
req('Consultar cuenta', 'GET', '/api/autenticacion/cuentas/{{accountId}}')
req('Cuentas ajenas al rol', 'GET', '/api/autenticacion/cuentas', 403, token='courierToken')
req('Crear cliente sin rol', 'POST', '/api/informacion/clientes', 403, {}, 'courierToken')

group('02 - Información y datos maestros')
client = {'cedula':'{{cedula}}','nombres':'Prueba','apellidos':'Automática','correo':'{{email}}','celular':'{{phone}}','direccion':'Quito - datos sintéticos','dirLatitud':-0.1807,'dirLongitud':-78.4678}
pre = """// Arrange: datos sintéticos diferentes por ejecución y cédula ecuatoriana válida.
const n=Math.floor(Math.random()*1000000).toString().padStart(6,'0');
const digits=('090'+n).split('').map(Number);
const sum=digits.reduce((s,x,i)=>{let v=x*(i%2===0?2:1);return s+(v>9?v-9:v)},0);
pm.collectionVariables.set('cedula',digits.join('')+((10-sum%10)%10));
pm.collectionVariables.set('email','test-'+Date.now()+'-'+n+'@example.invalid');
pm.collectionVariables.set('phone','099'+n+'1');
"""
req('Crear cliente - HU1', 'POST', '/api/informacion/clientes', 201, client,
    tests=save_id('clientId')+" pm.collectionVariables.set('clientCode',pm.response.json().codVerificacion); pm.expect(pm.response.json().codVerificacion).to.have.lengthOf(12);", pre=pre)
req('Cliente duplicado', 'POST', '/api/informacion/clientes', 409, client)
req('Cliente inválido', 'POST', '/api/informacion/clientes', 400, {})
req('Listar clientes', 'GET', '/api/informacion/clientes')
req('Consultar cliente sin revelar QR', 'GET', '/api/informacion/clientes/{{clientId}}', tests="pm.expect(pm.response.json()).not.to.have.property('codVerificacion');")
req('Actualizar dirección', 'PATCH', '/api/informacion/clientes/{{clientId}}', body={'direccion':'Quito - dirección actualizada'})
req('Verificar QR correcto', 'POST', '/api/informacion/clientes/{{clientId}}/verificar', body={'codigo':'{{clientCode}}'}, tests="pm.expect(pm.response.json().valido).to.eql(true);")
req('Verificar QR incorrecto', 'POST', '/api/informacion/clientes/{{clientId}}/verificar', body={'codigo':'XXXXXXXXXXXX'}, tests="pm.expect(pm.response.json().valido).to.eql(false);")
rep = {k:v for k,v in client.items() if k not in ('direccion','dirLatitud','dirLongitud')}
rep.update(codigoEmpleado='E2E-{{cedula}}', capacidadMaxima=3, disponible=True)
req('Crear repartidor - HU2', 'POST', '/api/informacion/repartidores', 201, rep, tests=save_id('temporaryCourierId'), pre=pre)
req('Repartidor duplicado', 'POST', '/api/informacion/repartidores', 409, rep)
req('Actualizar repartidor', 'PUT', '/api/informacion/repartidores/{{temporaryCourierId}}', body=rep)
req('Listar repartidores', 'GET', '/api/informacion/repartidores')
req('Consultar repartidor', 'GET', '/api/informacion/repartidores/{{temporaryCourierId}}')
req('Resolver empleado de la cuenta', 'GET', '/api/informacion/repartidores/codigo/EMP-1001', tests=save_id('courierId'))
req('Capacidad inválida', 'PUT', '/api/informacion/repartidores/{{temporaryCourierId}}', 400, {**rep,'capacidadMaxima':0})
package = {'idClienteRef':'{{clientId}}','descripcion':'Paquete de prueba','detalle':'Datos sintéticos','instruccionesManejo':'Frágil'}
for suffix in ['', '2']:
    req('Crear paquete '+(suffix or '1'), 'POST', '/api/informacion/paquetes', 201, package, tests=save_id('packageId'+suffix))
req('Paquete sin destinatario', 'POST', '/api/informacion/paquetes', 400, {**package,'idClienteRef':'00000000-0000-0000-0000-000000000000'})
req('Actualizar paquete', 'PUT', '/api/informacion/paquetes/{{packageId}}', body=package)
req('Consultar paquete', 'GET', '/api/informacion/paquetes/{{packageId}}')
req('Listar paquetes', 'GET', '/api/informacion/paquetes')
req('Límite excesivo', 'GET', '/api/informacion/paquetes?limite=201', 400)
req('Paquete inexistente', 'GET', '/api/informacion/paquetes/00000000-0000-0000-0000-000000000001', 404)

group('03 - Asignación, cola y contexto')
req('Crear recorrido', 'POST', '/api/entregas/recorridos', 201, {'idRepartidorRef':'{{courierId}}','fecha':'{{today}}','observaciones':'Recorrido E2E'}, tests=save_id('routeId'), pre="pm.collectionVariables.set('today',new Date().toISOString().slice(0,10));")
req('Listar recorridos', 'GET', '/api/entregas/recorridos')
req('Consultar recorrido', 'GET', '/api/entregas/recorridos/{{routeId}}')
for suffix in ['', '2']:
    req('Asignar entrega '+(suffix or '1'), 'POST', '/api/entregas', 201, {'idRecorrido':'{{routeId}}','idPaqueteRef':'{{packageId'+suffix+'}}','idClienteRef':'{{clientId}}'}, tests=save_id('deliveryId'+suffix)+(" pm.collectionVariables.set('tracking',pm.response.json().codigoRastreo); pm.environment.set('loadDeliveryId',pm.response.json().id);" if not suffix else ''))
req('Paquete ya asignado - HU4', 'POST', '/api/entregas', 409, {'idRecorrido':'{{routeId}}','idPaqueteRef':'{{packageId}}'})
req('Cola antes del turno - HU9', 'GET', '/api/entregas/rastreo/{{tracking}}', token=None, tests="pm.expect(pm.response.json().esSuTurno).to.eql(false);")
req('Seguimiento oculto antes del turno', 'GET', '/api/mapa/seguimiento/{{tracking}}', 404, token=None)
req('Listar entregas propias', 'GET', '/api/entregas', token='courierToken')
req('Consultar entrega', 'GET', '/api/entregas/{{deliveryId}}', token='courierToken')
req('Contexto agregado', 'GET', '/api/entregas/{{deliveryId}}/contexto', token='courierToken', tests="pm.expect(pm.response.json().repartidor.codigoEmpleado).to.eql('EMP-1001');")
req('Iniciar entrega - HU5', 'PATCH', '/api/entregas/{{deliveryId}}/estado', body={'estado':'En progreso'}, token='courierToken')
req('Un único destino activo', 'PATCH', '/api/entregas/{{deliveryId2}}/estado', 409, {'estado':'En progreso'}, 'courierToken')
req('No omitir QR por PATCH', 'PATCH', '/api/entregas/{{deliveryId}}/estado', 400, {'estado':'Completada'}, 'courierToken')

group('04 - Ubicación, trayectoria e incidencias')
gps = {'latitud':-0.1807,'longitud':-78.4678,'precisionMetros':5,'capturada':'{{gpsTime}}'}
req('Publicar GPS - HU8', 'POST', '/api/mapa/entregas/{{deliveryId}}/ubicaciones', 201, gps, 'courierToken', pre="pm.collectionVariables.set('gpsTime',new Date().toISOString());", tests="pm.expect(pm.response.json().punto.coordinates).to.eql([-78.4678,-0.1807]);")
req('Reintento GPS idempotente', 'POST', '/api/mapa/entregas/{{deliveryId}}/ubicaciones', 201, gps, 'courierToken')
req('Mismo instante con otro punto', 'POST', '/api/mapa/entregas/{{deliveryId}}/ubicaciones', 409, {**gps,'latitud':-0.1808}, 'courierToken')
req('Segunda posición', 'POST', '/api/mapa/entregas/{{deliveryId}}/ubicaciones', 201, {**gps,'longitud':-78.4669,'latitud':-0.1798}, 'courierToken', pre="pm.collectionVariables.set('gpsTime',new Date(Date.now()+10).toISOString());")
req('Coordenada inválida', 'POST', '/api/mapa/entregas/{{deliveryId}}/ubicaciones', 400, {**gps,'latitud':91}, 'courierToken')
req('GPS reservado al repartidor', 'POST', '/api/mapa/entregas/{{deliveryId}}/ubicaciones', 403, gps)
req('Seguimiento público y trayectoria', 'GET', '/api/mapa/seguimiento/{{tracking}}', token=None, tests="const p=pm.response.json(); pm.expect(p.geometriaCalculada.type).to.eql('LineString'); pm.expect(p.geometriaCalculada.coordinates).to.have.lengthOf(2); pm.expect(p.proximaConsultaSegundos).to.eql(120); pm.expect(p).not.to.have.property('idCliente'); pm.expect(pm.response.headers.get('Cache-Control')).to.include('no-store');")
req('Historial administrador', 'GET', '/api/mapa/entregas/{{deliveryId}}/traza', tests="pm.expect(pm.response.json().ubicaciones).to.have.lengthOf(2);")
req('Historial prohibido al repartidor', 'GET', '/api/mapa/entregas/{{deliveryId}}/traza', 403, token='courierToken')
req('Límite de historial', 'GET', '/api/mapa/entregas/{{deliveryId}}/traza?limite=1001', 400)
req('Incidencia - HU6', 'POST', '/api/entregas/{{deliveryId}}/incidencias', 201, {'tipo':'Tráfico','observaciones':'Prueba automática'}, 'courierToken')
req('Incidencia visible sin datos privados', 'GET', '/api/mapa/seguimiento/{{tracking}}', token=None, tests="pm.expect(pm.response.json().incidencias[0].tipo).to.eql('Tráfico'); pm.expect(pm.response.json().incidencias[0]).not.to.have.property('observaciones');")
req('Reanudar tras retraso', 'PATCH', '/api/entregas/{{deliveryId}}/estado', body={'estado':'En progreso'}, token='courierToken')

group('05 - Motor de rutas (simulación local)')
route = {'coordenadas':[[-78.4678,-0.1807],[-78.4669,-0.1798]]}
for mode, status in [('ok',200),('no-route',422),('error',503),('malformed',503),('slow',503)]:
    req('OSRM modo '+mode, 'GET', '/__mode/'+mode, token=None, base='{{osrmControl}}')
    req('Calcular ruta '+mode, 'POST', '/api/mapa/rutas', status, route,
        tests="pm.expect(pm.response.json().geometria.type).to.eql('LineString');" if status==200 else '')
req('Restablecer OSRM', 'GET', '/__mode/ok', token=None, base='{{osrmControl}}')
req('Ruta sin puntos', 'POST', '/api/mapa/rutas', 400, {'coordenadas':[]})

group('06 - Confirmación, cierre y estadísticas')
req('Código de cliente incorrecto', 'POST', '/api/entregas/{{deliveryId}}/confirmar', 400, {'codigo':'XXXXXXXXXXXX'}, 'courierToken')
req('Confirmar con QR del cliente - HU7', 'POST', '/api/entregas/{{deliveryId}}/confirmar', body={'codigo':'{{clientCode}}'}, token='courierToken', tests="pm.expect(pm.response.json().estado).to.eql('Completada');")
req('Privacidad tras completar', 'GET', '/api/mapa/seguimiento/{{tracking}}', 404, token=None)
req('No publicar GPS finalizado', 'POST', '/api/mapa/entregas/{{deliveryId}}/ubicaciones', 409, gps, 'courierToken')
req('Estado final inmutable', 'PATCH', '/api/entregas/{{deliveryId}}/estado', 409, {'estado':'En progreso'}, 'courierToken')
req('Sin incidencias tras completar', 'POST', '/api/entregas/{{deliveryId}}/incidencias', 409, {'tipo':'Tardía'}, 'courierToken')
req('Informe - HU3 HU10', 'GET', '/api/entregas/informe', tests="const r=pm.response.json(); pm.expect(r.entregadas).to.be.above(0); pm.expect(r.total).to.be.at.least(r.entregadas);")
req('Informe exige supervisor', 'GET', '/api/entregas/informe', 403, token='courierToken')
req('Cancelar segunda entrega', 'PATCH', '/api/entregas/{{deliveryId2}}/estado', body={'estado':'Cancelada'}, token='courierToken')
req('No borrar historial de recorrido', 'DELETE', '/api/entregas/recorridos/{{routeId}}', 409)

group('07 - Renovación y limpieza de datos propios')
req('Rotar refresh', 'POST', '/api/autenticacion/renovar', body={'refreshToken':'{{adminRefresh}}'}, token=None, tests="pm.collectionVariables.set('newRefresh',pm.response.json().refreshToken);")
req('Rechazar refresh consumido', 'POST', '/api/autenticacion/renovar', 401, {'refreshToken':'{{adminRefresh}}'}, None)
req('Cerrar sesión', 'POST', '/api/autenticacion/cerrar-sesion', 204, {'refreshToken':'{{newRefresh}}'})
req('Rechazar refresh revocado', 'POST', '/api/autenticacion/renovar', 401, {'refreshToken':'{{newRefresh}}'}, None)
req('Borrar repartidor temporal', 'DELETE', '/api/informacion/repartidores/{{temporaryCourierId}}', 204)
req('Crear recorrido vacío', 'POST', '/api/entregas/recorridos', 201, {'idRepartidorRef':'{{courierId}}','fecha':'{{today}}'}, tests=save_id('emptyRouteId'))
req('Borrar recorrido vacío', 'DELETE', '/api/entregas/recorridos/{{emptyRouteId}}', 204)
req('Crear cliente temporal para borrado', 'POST', '/api/informacion/clientes', 201, client, tests=save_id('cleanupClientId'), pre=pre)
req('Crear paquete temporal para borrado', 'POST', '/api/informacion/paquetes', 201,
    {**package,'idClienteRef':'{{cleanupClientId}}'}, tests=save_id('cleanupPackageId'))
req('No borrar cliente con paquete relacionado', 'DELETE', '/api/informacion/clientes/{{cleanupClientId}}', 409)
req('Borrar paquete temporal', 'DELETE', '/api/informacion/paquetes/{{cleanupPackageId}}', 204)
req('Borrar cliente temporal', 'DELETE', '/api/informacion/clientes/{{cleanupClientId}}', 204)
req('Cliente borrado no existe', 'GET', '/api/informacion/clientes/{{cleanupClientId}}', 404)
# Conservamos cliente y paquetes usados por entregas para mantener sus referencias históricas.

collection = {'info':{'name':'Trackfast - servicios y regresión completa','schema':'https://schema.getpostman.com/json/collection/v2.1.0/collection.json','description':'Datos sintéticos. Ejecutar en Testing aislado. Carpetas en orden. El motor vial usa una simulación explícita; los servicios y las BD son reales. No ejecutar sobre producción.'},
    'variable':[{'key':'invalidToken','value':'invalido'}], 'item':items}
path=ROOT/'postman/collections/Trackfast.postman_collection.json'
path.parent.mkdir(parents=True, exist_ok=True)
path.write_text(json.dumps(collection, ensure_ascii=False, indent=2)+'\n',encoding='utf-8')
env={'name':'Trackfast Testing local','values':[{'key':k,'value':v,'enabled':True} for k,v in {'baseUrl':'http://localhost:5084','osrmControl':'http://127.0.0.1:5085/osrm'}.items()], '_postman_variable_scope':'environment'}
path=ROOT/'postman/environments/Testing.postman_environment.json'
path.parent.mkdir(parents=True,exist_ok=True)
path.write_text(json.dumps(env,indent=2)+'\n',encoding='utf-8')
print(f'{sum(len(f["item"]) for f in items)} solicitudes generadas')
