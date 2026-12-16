"""Plan JMeter nativo, sin plugins: login real y mezcla de lectura autenticada."""
from pathlib import Path
import xml.etree.ElementTree as X

ROOT=Path(__file__).resolve().parents[1]

def prop(parent,name,value,kind='stringProp'):
    node=X.SubElement(parent,kind,name=name); node.text=str(value); return node

def component(tree,tag,name,gui,**attrs):
    node=X.SubElement(tree,tag,guiclass=gui,testclass=tag,testname=name,enabled='true',**attrs)
    return node,X.SubElement(tree,'hashTree')

def headers(tree, token=False):
    node,_=component(tree,'HeaderManager','JSON y JWT','HeaderPanel')
    values=X.SubElement(node,'collectionProp',name='HeaderManager.headers')
    for name,value in [('Content-Type','application/json')]+([('Authorization',"Bearer ${__P(accessToken,)}")] if token else []):
        el=X.SubElement(values,'elementProp',name='',elementType='Header')
        prop(el,'Header.name',name);prop(el,'Header.value',value)

def sampler(tree,name,port,path,method='GET',body=None,token=True,status=200):
    node,children=component(tree,'HTTPSamplerProxy',name,'HttpTestSampleGui')
    for key,value in {'domain':'${__P(host,127.0.0.1)}','port':port,'protocol':'http','path':path,'method':method,
                      'contentEncoding':'UTF-8','connect_timeout':'2000','response_timeout':'2000'}.items():
        prop(node,'HTTPSampler.'+key,value)
    for key,value in {'follow_redirects':'false','auto_redirects':'false','use_keepalive':'true','postBodyRaw':str(body is not None).lower()}.items():
        prop(node,'HTTPSampler.'+key,value,'boolProp')
    args=X.SubElement(node,'elementProp',name='HTTPsampler.Arguments',elementType='Arguments',guiclass='HTTPArgumentsPanel',testclass='Arguments',enabled='true')
    values=X.SubElement(args,'collectionProp',name='Arguments.arguments')
    if body is not None:
        arg=X.SubElement(values,'elementProp',name='',elementType='HTTPArgument')
        prop(arg,'HTTPArgument.always_encode','false','boolProp');prop(arg,'Argument.value',body);prop(arg,'Argument.metadata','=')
    headers(children,token)
    assertion,_=component(children,'ResponseAssertion','HTTP 200','AssertionGui')
    values=X.SubElement(assertion,'collectionProp',name='Asserion.test_strings')
    prop(values,str(status),str(status))
    prop(assertion,'Assertion.test_field','Assertion.response_code')
    prop(assertion,'Assertion.assume_success','false','boolProp');prop(assertion,'Assertion.test_type',8,'intProp')
    assertion,_=component(children,'DurationAssertion','RNF - menos de 2 segundos','DurationAssertionGui')
    prop(assertion,'DurationAssertion.duration','2000')
    return children

def group(tree,tag,name,threads,loops,ramp):
    node,children=component(tree,tag,name,'SetupThreadGroupGui' if tag=='SetupThreadGroup' else 'ThreadGroupGui')
    prop(node,'ThreadGroup.on_sample_error','stoptest' if tag=='SetupThreadGroup' else 'continue')
    loop=X.SubElement(node,'elementProp',name='ThreadGroup.main_controller',elementType='LoopController',guiclass='LoopControlPanel',testclass='LoopController',enabled='true')
    prop(loop,'LoopController.continue_forever','false','boolProp');prop(loop,'LoopController.loops',loops)
    prop(node,'ThreadGroup.num_threads',threads);prop(node,'ThreadGroup.ramp_time',ramp)
    prop(node,'ThreadGroup.scheduler','false','boolProp');prop(node,'ThreadGroup.same_user_on_next_iteration','true','boolProp')
    return children

doc=X.Element('jmeterTestPlan',version='1.2',properties='5.0',jmeter='5.6.3')
tree=X.SubElement(doc,'hashTree')
plan,tree=component(tree,'TestPlan','Trackfast - carga de servicios','TestPlanGui')
prop(plan,'TestPlan.comments','Solo Testing aislado. Autenticación real. Puertos directos para separar capacidad de servicios del límite 200/min del gateway.')
prop(plan,'TestPlan.functional_mode','false','boolProp');prop(plan,'TestPlan.serialize_threadgroups','true','boolProp')
setup=group(tree,'SetupThreadGroup','Obtener JWT administrador',1,1,1)
login=sampler(setup,'Login administrador','${__P(authPort,5081)}','/api/autenticacion/iniciar-sesion','POST','{"usuario":"admin","clave":"Admin123!"}',False)
extractor,_=component(login,'JSONPostProcessor','Extraer JWT','JSONPostProcessorGui')
prop(extractor,'JSONPostProcessor.referenceNames','accessToken');prop(extractor,'JSONPostProcessor.jsonPathExprs','$.accessToken')
prop(extractor,'JSONPostProcessor.match_numbers','1');prop(extractor,'JSONPostProcessor.defaultValues','MISSING')
post,_=component(login,'JSR223PostProcessor','Compartir JWT entre usuarios','TestBeanGUI')
prop(post,'scriptLanguage','groovy');prop(post,'cacheKey','true')
prop(post,'script',"def token=vars.get('accessToken'); if (!token || token=='MISSING') { SampleResult.setSuccessful(false); } else { props.put('accessToken',token); }")
load=group(tree,'ThreadGroup','Lecturas concurrentes','${__P(threads,5)}','${__P(loops,10)}','${__P(ramp,5)}')
timer,_=component(load,'ConstantTimer','Pausa entre solicitudes','ConstantTimerGui');prop(timer,'ConstantTimer.delay','${__P(pause,100)}')
sampler(load,'Auth - validar','${__P(authPort,5081)}','/api/autenticacion/validar','POST','{}')
sampler(load,'Info - cliente','${__P(infoPort,5080)}','/api/informacion/clientes/30000000-0000-4000-8000-000000000001')
sampler(load,'Entregas - contexto','${__P(deliveriesPort,5082)}','/api/entregas/${__P(deliveryId,55555555-5555-5555-5555-555555555555)}/contexto')
sampler(load,'Entregas - informe','${__P(deliveriesPort,5082)}','/api/entregas/informe')
sampler(load,'Mapa - trayectoria','${__P(mapPort,5083)}','/api/mapa/entregas/${__P(deliveryId,55555555-5555-5555-5555-555555555555)}/traza')
path=ROOT/'tests/jmeter/Trackfast.jmx';path.parent.mkdir(parents=True,exist_ok=True)
X.indent(doc,space='  ')
X.ElementTree(doc).write(path,encoding='utf-8',xml_declaration=True)

# Perfil independiente de escritura GPS; el script prepara y finaliza una entrega propia.
doc=X.Element('jmeterTestPlan',version='1.2',properties='5.0',jmeter='5.6.3')
tree=X.SubElement(doc,'hashTree')
plan,tree=component(tree,'TestPlan','Trackfast - escritura GPS','TestPlanGui')
prop(plan,'TestPlan.comments','Entrega sintética activa creada por run-load.py --profile gps. La frecuencia se acelera para medir capacidad; en uso normal consultar/publicar cada 120 segundos.')
prop(plan,'TestPlan.serialize_threadgroups','true','boolProp')
setup=group(tree,'SetupThreadGroup','Autenticar repartidor',1,1,1)
login=sampler(setup,'Login repartidor','${__P(authPort,5081)}','/api/autenticacion/iniciar-sesion','POST','{"usuario":"repartidor","clave":"Repartidor123!"}',False)
extractor,_=component(login,'JSONPostProcessor','Extraer JWT','JSONPostProcessorGui')
prop(extractor,'JSONPostProcessor.referenceNames','accessToken');prop(extractor,'JSONPostProcessor.jsonPathExprs','$.accessToken')
prop(extractor,'JSONPostProcessor.match_numbers','1');prop(extractor,'JSONPostProcessor.defaultValues','MISSING')
post,_=component(login,'JSR223PostProcessor','Preparar captura y JWT','TestBeanGUI')
prop(post,'scriptLanguage','groovy');prop(post,'cacheKey','true')
prop(post,'script',"def token=vars.get('accessToken'); if (!token || token=='MISSING') { SampleResult.setSuccessful(false); } else { props.put('accessToken',token); props.put('gpsSequence',new java.util.concurrent.atomic.AtomicLong(System.currentTimeMillis())); }")
load=group(tree,'ThreadGroup','Escrituras simultáneas del dispositivo asignado','${__P(threads,5)}','${__P(loops,10)}','${__P(ramp,5)}')
timer,_=component(load,'ConstantTimer','Pausa GPS','ConstantTimerGui');prop(timer,'ConstantTimer.delay','${__P(pause,100)}')
gps=sampler(load,'Mapa - persistir GPS','${__P(mapPort,5083)}','/api/mapa/entregas/${__P(deliveryId,)}/ubicaciones','POST',
    '{"latitud":-0.1807,"longitud":-78.4678,"precisionMetros":5,"capturada":"${captured}"}',True,201)
pre,_=component(gps,'JSR223PreProcessor','Instante único por muestra','TestBeanGUI')
prop(pre,'scriptLanguage','groovy');prop(pre,'cacheKey','true')
prop(pre,'script',"def seq=props.get('gpsSequence'); long t=seq.updateAndGet({v -> Math.max(v+1,System.currentTimeMillis())} as java.util.function.LongUnaryOperator); vars.put('captured',java.time.Instant.ofEpochMilli(t).toString());")
path=ROOT/'tests/jmeter/Gps.jmx'
X.indent(doc,space='  ')
X.ElementTree(doc).write(path,encoding='utf-8',xml_declaration=True)
