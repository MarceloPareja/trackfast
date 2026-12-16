# Inventario completo de pruebas .NET

Generado: 2026-12-15T21:18:33-05:00. Fuente: `artifacts\delivery-tests`. Cada fila es un caso ejecutado, incluyendo las variantes de Theory.

| Proyecto | Caso | Resultado | Segundos |
| --- | --- | --- | --- |
| Trackfast.Auth.Tests | Autenticacion.AutenticacionApiTests.CredencialesInvalidasNoEmitenTokens(usuario: "admin", clave: "incorrecta") | Passed | 0.2367 |
| Trackfast.Auth.Tests | Autenticacion.AutenticacionApiTests.CredencialesInvalidasNoEmitenTokens(usuario: "no-existe", clave: "Admin123!") | Passed | 0.3082 |
| Trackfast.Auth.Tests | Autenticacion.AutenticacionApiTests.CuentaDeshabilitadaNoIniciaNiRenuevaSesion | Passed | 0.3295 |
| Trackfast.Auth.Tests | Autenticacion.AutenticacionApiTests.DosRenovacionesSimultaneasSoloConsumenUnaVezElToken | Passed | 0.4398 |
| Trackfast.Auth.Tests | Autenticacion.AutenticacionApiTests.RenovacionRotaTokenYCierreLoRevoca | Passed | 0.3924 |
| Trackfast.Auth.Tests | Autenticacion.AutenticacionApiTests.RepartidorNoPuedeAdministrarCuentas | Passed | 0.2626 |
| Trackfast.Auth.Tests | Autenticacion.AutenticacionApiTests.TokenDeRenovacionCaducadoNoEmiteSesion | Passed | 0.2641 |
| Trackfast.Auth.Tests | Autenticacion.AutenticacionApiTests.TokenLeidoPorDosTransaccionesNoSeRevocaDosVeces | Passed | 4.0789 |
| Trackfast.Auth.Tests | Autenticacion.PasswordHasherTests.HashAndVerifyRoundTrip | Passed | 0.1082 |
| Trackfast.Auth.Tests | Autenticacion.PasswordHasherTests.HashCorruptoNoProduceExcepcion(hash: "-1.YQ==.Yg==") | Passed | 0.0003 |
| Trackfast.Auth.Tests | Autenticacion.PasswordHasherTests.HashCorruptoNoProduceExcepcion(hash: "0.YQ==.Yg==") | Passed | 0.0002 |
| Trackfast.Auth.Tests | Autenticacion.PasswordHasherTests.HashCorruptoNoProduceExcepcion(hash: "120000..") | Passed | 0.0000 |
| Trackfast.Auth.Tests | Autenticacion.PasswordHasherTests.HashCorruptoNoProduceExcepcion(hash: "120000.no-base64.no-base64") | Passed | 0.0001 |
| Trackfast.Auth.Tests | Autenticacion.PasswordHasherTests.InvalidHashIsRejected | Passed | 0.0002 |
| Trackfast.Auth.Tests | Autenticacion.PasswordHasherTests.SamePasswordProducesDifferentHashes | Passed | 0.0577 |
| Trackfast.Auth.Tests | Autenticacion.RefreshTokenGeneratorTests.GeneratedTokensAreUniqueAndVerifiable | Passed | 0.0244 |
| Trackfast.Auth.Tests | Autenticacion.TokenJwtGeneratorTests.TokenVinculaRepartidorConSuCodigoDeEmpleadoSinExponerLaClave | Passed | 0.1316 |
| Trackfast.Auth.Tests | DocumentationTests.DocumentationIsNotExposedOutsideDevelopment(environment: "Production") | Passed | 0.9399 |
| Trackfast.Auth.Tests | DocumentationTests.DocumentationIsNotExposedOutsideDevelopment(environment: "Staging") | Passed | 0.0811 |
| Trackfast.Auth.Tests | DocumentationTests.DocumentationIsNotExposedOutsideDevelopment(environment: "Testing") | Passed | 0.1389 |
| Trackfast.Auth.Tests | DocumentationTests.HealthEndpointIsAvailable | Passed | 0.0821 |
| Trackfast.Auth.Tests | DocumentationTests.OpenApiDocumentIdentifiesTheAuthService | Passed | 0.3638 |
| Trackfast.Auth.Tests | DocumentationTests.SwaggerUiIsAvailableInDevelopment | Passed | 0.2543 |
| Trackfast.Entregas.Tests | DocumentationTests.ApiDocumentationExists | Passed | 0.0031 |
| Trackfast.Entregas.Tests | DocumentationTests.DocumentationIsNotExposedOutsideDevelopment(environment: "Production") | Passed | 0.1347 |
| Trackfast.Entregas.Tests | DocumentationTests.DocumentationIsNotExposedOutsideDevelopment(environment: "Staging") | Passed | 0.2613 |
| Trackfast.Entregas.Tests | DocumentationTests.DocumentationIsNotExposedOutsideDevelopment(environment: "Testing") | Passed | 0.0940 |
| Trackfast.Entregas.Tests | DocumentationTests.HealthEndpointIsAvailable | Passed | 0.1019 |
| Trackfast.Entregas.Tests | DocumentationTests.OpenApiDocumentIdentifiesTheDeliveryService | Passed | 0.5165 |
| Trackfast.Entregas.Tests | DocumentationTests.ReadmeDescribesTheDeliveryService | Passed | 0.0186 |
| Trackfast.Entregas.Tests | DocumentationTests.SwaggerUiIsAvailableInDevelopment | Passed | 1.3327 |
| Trackfast.Entregas.Tests | Entregas.AsignacionServiceTests.AsignacionInvalidaNoPersisteEntrega(paqueteAusente: False, noDisponible: True, estado: 409) | Passed | 0.0069 |
| Trackfast.Entregas.Tests | Entregas.AsignacionServiceTests.AsignacionInvalidaNoPersisteEntrega(paqueteAusente: True, noDisponible: False, estado: 404) | Passed | 0.0007 |
| Trackfast.Entregas.Tests | Entregas.AsignacionServiceTests.AsignacionValidaRegistraEstadoInicialYCodigoNoPredecible | Passed | 0.0114 |
| Trackfast.Entregas.Tests | Entregas.AsignacionServiceTests.CapacidadODuplicadoImpidenAsignacion(activas: 0, duplicado: True) | Passed | 0.0251 |
| Trackfast.Entregas.Tests | Entregas.AsignacionServiceTests.CapacidadODuplicadoImpidenAsignacion(activas: 2, duplicado: False) | Passed | 0.0006 |
| Trackfast.Entregas.Tests | Entregas.AsignacionServiceTests.ClienteDePaqueteNoSeSustituyeDuranteAsignacion | Passed | 0.0022 |
| Trackfast.Entregas.Tests | Entregas.ConfirmacionIdentidadTests.CambioDeEstadoNoPermiteOmitirElQR | Passed | 0.0033 |
| Trackfast.Entregas.Tests | Entregas.ConfirmacionIdentidadTests.CodigoInternoDeEntregaNoSustituyeLaIdentidadDelCliente | Passed | 0.0046 |
| Trackfast.Entregas.Tests | Entregas.ConfirmacionIdentidadTests.QRDelClienteConfirmaEntregaAsignada | Passed | 0.0248 |
| Trackfast.Entregas.Tests | Entregas.ConfirmacionIdentidadTests.RepartidorNoPuedeIrHaciaDosClientesSimultaneamente | Passed | 0.0109 |
| Trackfast.Entregas.Tests | Entregas.EntregaApiTests.CapacidadYPaqueteUnicoSeAplicanConPersistenciaReal(capacidad: 1, mismoPaquete: False) | Passed | 0.1267 |
| Trackfast.Entregas.Tests | Entregas.EntregaApiTests.CapacidadYPaqueteUnicoSeAplicanConPersistenciaReal(capacidad: 10, mismoPaquete: True) | Passed | 0.1636 |
| Trackfast.Entregas.Tests | Entregas.EntregaApiTests.CicloCompletoMantieneHistorialEstadisticasYPrivacidad | Passed | 0.4158 |
| Trackfast.Entregas.Tests | Entregas.EntregaApiTests.DosSolicitudesSimultaneasRespetanLaCapacidadDelRepartidor | Passed | 0.1193 |
| Trackfast.Entregas.Tests | Entregas.EntregaApiTests.EntregaAjenaNoSeConsultaNiModifica | Passed | 0.1727 |
| Trackfast.Entregas.Tests | Entregas.EntregaApiTests.EstadoInvalidoNoModificaEntrega(estado: "", status: 400) | Passed | 0.8661 |
| Trackfast.Entregas.Tests | Entregas.EntregaApiTests.EstadoInvalidoNoModificaEntrega(estado: "Completada", status: 400) | Passed | 0.1636 |
| Trackfast.Entregas.Tests | Entregas.EntregaApiTests.EstadoInvalidoNoModificaEntrega(estado: "Desconocido", status: 400) | Passed | 0.1528 |
| Trackfast.Entregas.Tests | Entregas.EntregaApiTests.EstadoInvalidoNoModificaEntrega(estado: "Retrasada", status: 409) | Passed | 0.1255 |
| Trackfast.Entregas.Tests | Entregas.EntregaApiTests.PaginacionFueraDeLimitesEsRechazada(pagina: 0, limite: 10) | Passed | 0.1589 |
| Trackfast.Entregas.Tests | Entregas.EntregaApiTests.PaginacionFueraDeLimitesEsRechazada(pagina: 1, limite: 201) | Passed | 0.0443 |
| Trackfast.Entregas.Tests | Entregas.EntregaApiTests.RolesNoAutorizadosNoCreanRecorridos(rol: "", status: 401) | Passed | 0.0125 |
| Trackfast.Entregas.Tests | Entregas.EntregaApiTests.RolesNoAutorizadosNoCreanRecorridos(rol: "Otro", status: 403) | Passed | 0.0119 |
| Trackfast.Entregas.Tests | Entregas.EntregaPersistenciaTests.AgregarHistorialEIncidenciaNoIntentaActualizarFilasInexistentes | Passed | 0.1523 |
| Trackfast.Entregas.Tests | Entregas.EntregaPersistenciaTests.EscrituraObsoletaNoSobrescribeEstadoDeOtraSolicitud | Passed | 0.0393 |
| Trackfast.Entregas.Tests | Entregas.EntregaPersistenciaTests.IncidenciaConcurrenteNoSeAgregaDespuesDeFinalizarEntrega | Passed | 0.0952 |
| Trackfast.Entregas.Tests | Entregas.EntregaPersistenciaTests.PaqueteNoPuedeAsignarseDosVecesAunqueLasSolicitudesSeanConcurrentes | Passed | 1.5446 |
| Trackfast.Entregas.Tests | Entregas.EstadoEntregaValidatorTests.MapeaElEstadoDeLaEntregaAlEstadoDelPaquete(estadoEntrega: "Asignada", esperado: "Pendiente") | Passed | 0.0000 |
| Trackfast.Entregas.Tests | Entregas.EstadoEntregaValidatorTests.MapeaElEstadoDeLaEntregaAlEstadoDelPaquete(estadoEntrega: "Cancelada", esperado: "Almacenado") | Passed | 0.0004 |
| Trackfast.Entregas.Tests | Entregas.EstadoEntregaValidatorTests.MapeaElEstadoDeLaEntregaAlEstadoDelPaquete(estadoEntrega: "Completada", esperado: "Entregado") | Passed | 0.0003 |
| Trackfast.Entregas.Tests | Entregas.EstadoEntregaValidatorTests.MapeaElEstadoDeLaEntregaAlEstadoDelPaquete(estadoEntrega: "En progreso", esperado: "En distribución") | Passed | 0.0000 |
| Trackfast.Entregas.Tests | Entregas.EstadoEntregaValidatorTests.MapeaElEstadoDeLaEntregaAlEstadoDelPaquete(estadoEntrega: "Retrasada", esperado: "En distribución") | Passed | 0.0000 |
| Trackfast.Entregas.Tests | Entregas.EstadoEntregaValidatorTests.NormalizaElEstadoIgnorandoMayusculasYEspacios(entrada: "  Retrasada  ", esperado: "Retrasada") | Passed | 0.0014 |
| Trackfast.Entregas.Tests | Entregas.EstadoEntregaValidatorTests.NormalizaElEstadoIgnorandoMayusculasYEspacios(entrada: "EN PROGRESO", esperado: "En progreso") | Passed | 0.0003 |
| Trackfast.Entregas.Tests | Entregas.EstadoEntregaValidatorTests.NormalizaElEstadoIgnorandoMayusculasYEspacios(entrada: "asignada", esperado: "Asignada") | Passed | 0.0000 |
| Trackfast.Entregas.Tests | Entregas.EstadoEntregaValidatorTests.NormalizaElEstadoIgnorandoMayusculasYEspacios(entrada: "completada", esperado: "Completada") | Passed | 0.0000 |
| Trackfast.Entregas.Tests | Entregas.EstadoEntregaValidatorTests.UnEstadoDesconocidoNoSeNormaliza | Passed | 0.0006 |
| Trackfast.Entregas.Tests | Entregas.EstadoEntregaValidatorTests.ValidaLasTransicionesPermitidas(actual: "Asignada", nuevo: "Cancelada", esperado: True) | Passed | 0.0000 |
| Trackfast.Entregas.Tests | Entregas.EstadoEntregaValidatorTests.ValidaLasTransicionesPermitidas(actual: "Asignada", nuevo: "Completada", esperado: False) | Passed | 0.0000 |
| Trackfast.Entregas.Tests | Entregas.EstadoEntregaValidatorTests.ValidaLasTransicionesPermitidas(actual: "Asignada", nuevo: "En progreso", esperado: True) | Passed | 0.0000 |
| Trackfast.Entregas.Tests | Entregas.EstadoEntregaValidatorTests.ValidaLasTransicionesPermitidas(actual: "Cancelada", nuevo: "Completada", esperado: False) | Passed | 0.0000 |
| Trackfast.Entregas.Tests | Entregas.EstadoEntregaValidatorTests.ValidaLasTransicionesPermitidas(actual: "Completada", nuevo: "En progreso", esperado: False) | Passed | 0.0000 |
| Trackfast.Entregas.Tests | Entregas.EstadoEntregaValidatorTests.ValidaLasTransicionesPermitidas(actual: "En progreso", nuevo: "Completada", esperado: True) | Passed | 0.0000 |
| Trackfast.Entregas.Tests | Entregas.EstadoEntregaValidatorTests.ValidaLasTransicionesPermitidas(actual: "En progreso", nuevo: "Retrasada", esperado: True) | Passed | 0.0173 |
| Trackfast.Entregas.Tests | Entregas.EstadoEntregaValidatorTests.ValidaLasTransicionesPermitidas(actual: "Retrasada", nuevo: "En progreso", esperado: True) | Passed | 0.0006 |
| Trackfast.Entregas.Tests | Entregas.InfoClientTests.ErroresHTTPPreservanContratoDeIntegracion(upstream: 401, esperado: 403) | Passed | 0.0009 |
| Trackfast.Entregas.Tests | Entregas.InfoClientTests.ErroresHTTPPreservanContratoDeIntegracion(upstream: 403, esperado: 403) | Passed | 0.0749 |
| Trackfast.Entregas.Tests | Entregas.InfoClientTests.ErroresHTTPPreservanContratoDeIntegracion(upstream: 500, esperado: 503) | Passed | 0.0002 |
| Trackfast.Entregas.Tests | Entregas.InfoClientTests.ErroresHTTPPreservanContratoDeIntegracion(upstream: 503, esperado: 503) | Passed | 0.0001 |
| Trackfast.Entregas.Tests | Entregas.InfoClientTests.RespuestaMalformadaEsErrorDeIntegracion(body: "no-json") | Passed | 0.0021 |
| Trackfast.Entregas.Tests | Entregas.InfoClientTests.RespuestaMalformadaEsErrorDeIntegracion(body: "null") | Passed | 0.0149 |
| Trackfast.Entregas.Tests | Entregas.InfoClientTests.RespuestaMalformadaEsErrorDeIntegracion(body: "{}") | Passed | 0.0012 |
| Trackfast.Gateway.Tests | DocumentationTests.ApiDocumentationExists | Passed | 0.0011 |
| Trackfast.Gateway.Tests | DocumentationTests.ReadmeDescribesTheGatewayRoutes | Passed | 0.0221 |
| Trackfast.Gateway.Tests | GatewayTests.CorrelationIdIsReturnedToTheClient | Passed | 0.0688 |
| Trackfast.Gateway.Tests | GatewayTests.HealthEndpointIsAvailable | Passed | 0.0643 |
| Trackfast.Gateway.Tests | GatewayTests.ProtectedRouteRejectsRequestsWithoutToken | Passed | 0.0930 |
| Trackfast.Gateway.Tests | GatewayTests.RutasPublicasDeMapaYTornoNoExigenJWTYLasPrivadasSi(path: "/api/entregas/rastreo/codigo-sintetico", estado: 502) | Passed | 2.3241 |
| Trackfast.Gateway.Tests | GatewayTests.RutasPublicasDeMapaYTornoNoExigenJWTYLasPrivadasSi(path: "/api/mapa/entregas/00000000-0000-0000-0000-0000000"···, estado: 401) | Passed | 1.1757 |
| Trackfast.Gateway.Tests | GatewayTests.RutasPublicasDeMapaYTornoNoExigenJWTYLasPrivadasSi(path: "/api/mapa/seguimiento/codigo-sintetico", estado: 502) | Passed | 2.1065 |
| Trackfast.Info.Tests | AutorizacionTests.UsuarioNoAutorizadoNoPuedeCrearClientes | Passed | 0.8645 |
| Trackfast.Info.Tests | Clientes.ClienteApiTests.CodigoIncorrectoDevuelveFalseYCodigoInvalidoDevuelve400 | Passed | 0.0928 |
| Trackfast.Info.Tests | Clientes.ClienteApiTests.ConsultarPorCedulaDistingueInexistenteDeInvalida | Passed | 0.0350 |
| Trackfast.Info.Tests | Clientes.ClienteApiTests.CreacionesConcurrentesNoDuplicanLaCedulaNiProducen500 | Passed | 0.0737 |
| Trackfast.Info.Tests | Clientes.ClienteApiTests.CrearRechazaDatosUnicosDuplicadosCon409(campo: "cedula") | Passed | 0.0698 |
| Trackfast.Info.Tests | Clientes.ClienteApiTests.CrearRechazaDatosUnicosDuplicadosCon409(campo: "celular") | Passed | 1.4548 |
| Trackfast.Info.Tests | Clientes.ClienteApiTests.CrearRechazaDatosUnicosDuplicadosCon409(campo: "celularInternacional") | Passed | 0.0869 |
| Trackfast.Info.Tests | Clientes.ClienteApiTests.CrearRechazaEntradasInvalidasCon400(campo: "cedula") | Passed | 0.0599 |
| Trackfast.Info.Tests | Clientes.ClienteApiTests.CrearRechazaEntradasInvalidasCon400(campo: "celular") | Passed | 0.0463 |
| Trackfast.Info.Tests | Clientes.ClienteApiTests.CrearRechazaEntradasInvalidasCon400(campo: "correo") | Passed | 0.0428 |
| Trackfast.Info.Tests | Clientes.ClienteApiTests.CrearRechazaEntradasInvalidasCon400(campo: "nombres") | Passed | 0.0687 |
| Trackfast.Info.Tests | Clientes.ClienteApiTests.CrearRechazaEntradasInvalidasCon400(campo: "ubicacion") | Passed | 0.0355 |
| Trackfast.Info.Tests | Clientes.ClienteApiTests.CrudCompletoConservaDatosYNoExponeElCodigoEnConsultas | Passed | 0.3516 |
| Trackfast.Info.Tests | Clientes.ClienteApiTests.OperacionesSobreIdInexistenteResponden404(operacion: "actualizar") | Passed | 0.0290 |
| Trackfast.Info.Tests | Clientes.ClienteApiTests.OperacionesSobreIdInexistenteResponden404(operacion: "consultar") | Passed | 0.0269 |
| Trackfast.Info.Tests | Clientes.ClienteApiTests.OperacionesSobreIdInexistenteResponden404(operacion: "eliminar") | Passed | 0.0309 |
| Trackfast.Info.Tests | Clientes.ClienteApiTests.OperacionesSobreIdInexistenteResponden404(operacion: "verificar") | Passed | 0.0286 |
| Trackfast.Info.Tests | Clientes.ClienteApiTests.PatchInvalidoNoModificaElCliente(cuerpo: "{\"dirLatitud\":-2.1}") | Passed | 0.1091 |
| Trackfast.Info.Tests | Clientes.ClienteApiTests.PatchInvalidoNoModificaElCliente(cuerpo: "{\"dirLatitud\":40,\"dirLongitud\":-79}") | Passed | 0.0829 |
| Trackfast.Info.Tests | Clientes.ClienteApiTests.PatchInvalidoNoModificaElCliente(cuerpo: "{\"nombres\":\" \"}") | Passed | 0.0694 |
| Trackfast.Info.Tests | Clientes.ClienteApiTests.PatchInvalidoNoModificaElCliente(cuerpo: "{}") | Passed | 0.0807 |
| Trackfast.Info.Tests | Clientes.ClienteApiTests.PatchRechazaCelularAjenoPeroPermiteElPropioEnOtroFormato | Passed | 0.1252 |
| Trackfast.Info.Tests | Clientes.ClienteApiTests.ServicioAplicaLaReglaDeNegocioSinDependerDelControlador | Passed | 0.0533 |
| Trackfast.Info.Tests | Configuration.PostgresConnectionFactoryTests.ConstruyeLaCadenaDesdeLaSeccionDelPerfil | Passed | 0.0061 |
| Trackfast.Info.Tests | Configuration.PostgresConnectionFactoryTests.DevuelveNullCuandoNoHayHostConfigurado | Passed | 0.0005 |
| Trackfast.Info.Tests | Configuration.PostgresConnectionFactoryTests.LasVariablesDeEntornoTienenPrioridadSobreLaSeccion | Passed | 0.0649 |
| Trackfast.Info.Tests | Configuration.PostgresConnectionFactoryTests.PriorizaLaCadenaDeConexionDirecta | Passed | 0.0003 |
| Trackfast.Info.Tests | DatosMaestrosTests.RegistrarRepartidorPermiteResolverCodigoDeEmpleado | Passed | 0.4091 |
| Trackfast.Info.Tests | DatosMaestrosTests.RepartidorDuplicadoRespondeConflicto | Passed | 0.3082 |
| Trackfast.Info.Tests | DocumentationTests.DocumentationIsNotExposedOutsideDevelopment(environment: "Production") | Passed | 0.0960 |
| Trackfast.Info.Tests | DocumentationTests.DocumentationIsNotExposedOutsideDevelopment(environment: "Staging") | Passed | 0.1209 |
| Trackfast.Info.Tests | DocumentationTests.DocumentationIsNotExposedOutsideDevelopment(environment: "Testing") | Passed | 0.8781 |
| Trackfast.Info.Tests | DocumentationTests.OpenApiDocumentIdentifiesTheInfoService | Passed | 0.5312 |
| Trackfast.Info.Tests | DocumentationTests.SwaggerUiIsAvailableInDevelopment | Passed | 0.4591 |
| Trackfast.Info.Tests | MaestrosServiceTests.CapacidadFueraDeRangoNoSeGuarda(capacidad: 0) | Passed | 0.0041 |
| Trackfast.Info.Tests | MaestrosServiceTests.CapacidadFueraDeRangoNoSeGuarda(capacidad: 1001) | Passed | 0.0009 |
| Trackfast.Info.Tests | MaestrosServiceTests.DuplicadosNoSeGuardan(campo: "cedula") | Passed | 0.0042 |
| Trackfast.Info.Tests | MaestrosServiceTests.DuplicadosNoSeGuardan(campo: "codigo") | Passed | 0.0025 |
| Trackfast.Info.Tests | MaestrosServiceTests.DuplicadosNoSeGuardan(campo: "correo") | Passed | 0.0026 |
| Trackfast.Info.Tests | MaestrosServiceTests.DuplicadosNoSeGuardan(campo: "telefono") | Passed | 0.0027 |
| Trackfast.Info.Tests | MaestrosServiceTests.EliminarInexistenteNoConfirmaExito | Passed | 0.0141 |
| Trackfast.Info.Tests | MaestrosServiceTests.NormalizaRepartidorYConservaSuIdentidadAlActualizar | Passed | 0.1133 |
| Trackfast.Info.Tests | MaestrosServiceTests.PaginacionInvalidaNoConsultaPersistencia(pagina: 0, limite: 10) | Passed | 0.0201 |
| Trackfast.Info.Tests | MaestrosServiceTests.PaginacionInvalidaNoConsultaPersistencia(pagina: 1, limite: 0) | Passed | 0.0000 |
| Trackfast.Info.Tests | MaestrosServiceTests.PaginacionInvalidaNoConsultaPersistencia(pagina: 1, limite: 201) | Passed | 0.0006 |
| Trackfast.Info.Tests | Seed.TestingDatabaseInitializerTests.CargaTodasLasTablasYSePuedeRepetir | Passed | 4.4309 |
| Trackfast.Info.Tests | Seed.TestingDatabaseInitializerTests.ElArranqueEnTestingEjecutaElSeedAutomaticamente | Passed | 2.1701 |
| Trackfast.Info.Tests | Seed.TestingSeedResourceTests.ElScriptDeTestingEstaIncrustadoEnLaApi | Passed | 0.0278 |
| Trackfast.Mapa.Tests | EntregaContextClientTests.ContextoIncompletoEsIndisponibilidadNoError500(body: "{\"entrega\":null,\"repartidor\":null}") | Passed | 0.0114 |
| Trackfast.Mapa.Tests | EntregaContextClientTests.ContextoIncompletoEsIndisponibilidadNoError500(body: "{\"entrega\":{}}") | Passed | 0.0002 |
| Trackfast.Mapa.Tests | EntregaContextClientTests.ContextoIncompletoEsIndisponibilidadNoError500(body: "{}") | Passed | 0.0336 |
| Trackfast.Mapa.Tests | MapaApiTests.RegistrarPosicionExigeAutenticacion | Passed | 0.9217 |
| Trackfast.Mapa.Tests | MapaApiTests.SeguimientoPublicoDevuelveTrayectoriaSinIdentificadoresPrivados | Passed | 0.3035 |
| Trackfast.Mapa.Tests | MongoRepositoryTests.CapturasDistintasEnElMismoInstanteProducenConflicto | Passed | 0.0921 |
| Trackfast.Mapa.Tests | MongoRepositoryTests.PersistenciaUsaGeoJsonYTrazaDelRecorrido | Passed | 0.1319 |
| Trackfast.Mapa.Tests | MongoRepositoryTests.ReintentoDeMismaCapturaEsIdempotente | Passed | 1.2311 |
| Trackfast.Mapa.Tests | RutaHttpTests.CancelacionDelSolicitanteSePropaga | Passed | 0.0026 |
| Trackfast.Mapa.Tests | RutaHttpTests.FallosDelMotorNoFabricanUnaRuta(status: 200, body: "no-json", esperado: 503) | Passed | 0.0018 |
| Trackfast.Mapa.Tests | RutaHttpTests.FallosDelMotorNoFabricanUnaRuta(status: 200, body: "{\"code\":\"NoRoute\"}", esperado: 422) | Passed | 0.0002 |
| Trackfast.Mapa.Tests | RutaHttpTests.FallosDelMotorNoFabricanUnaRuta(status: 200, body: "{\"code\":\"Ok\",\"routes\":[]}", esperado: 503) | Passed | 0.0096 |
| Trackfast.Mapa.Tests | RutaHttpTests.FallosDelMotorNoFabricanUnaRuta(status: 200, body: "{}", esperado: 503) | Passed | 0.0001 |
| Trackfast.Mapa.Tests | RutaHttpTests.FallosDelMotorNoFabricanUnaRuta(status: 429, body: "{}", esperado: 503) | Passed | 0.0329 |
| Trackfast.Mapa.Tests | RutaHttpTests.FallosDelMotorNoFabricanUnaRuta(status: 500, body: "<html>Error</html>", esperado: 503) | Passed | 0.0008 |
| Trackfast.Mapa.Tests | RutaHttpTests.TraduceDistanciaTiempoYGeoJson | Passed | 0.0080 |
| Trackfast.Mapa.Tests | RutaServiceTests.RutaRechazaCantidadInvalidaDePuntos(cantidad: 0) | Passed | 0.0002 |
| Trackfast.Mapa.Tests | RutaServiceTests.RutaRechazaCantidadInvalidaDePuntos(cantidad: 1) | Passed | 0.0008 |
| Trackfast.Mapa.Tests | RutaServiceTests.RutaRechazaCantidadInvalidaDePuntos(cantidad: 101) | Passed | 0.0041 |
| Trackfast.Mapa.Tests | RutaServiceTests.RutaRechazaCoordenadasInvalidas(longitud: -181, latitud: -2) | Passed | 0.0158 |
| Trackfast.Mapa.Tests | RutaServiceTests.RutaRechazaCoordenadasInvalidas(longitud: -79, latitud: 91) | Passed | 0.0000 |
| Trackfast.Mapa.Tests | RutaServiceTests.RutaRechazaCoordenadasInvalidas(longitud: NaN, latitud: -2) | Passed | 0.0005 |
| Trackfast.Mapa.Tests | RutaServiceTests.RutaRespetaOrdenYFormatoDeOSRM | Passed | 0.0144 |
| Trackfast.Mapa.Tests | SeguimientoServiceTests.HistorialRechazaLimitesNoAcotados(limite: 0) | Passed | 0.0030 |
| Trackfast.Mapa.Tests | SeguimientoServiceTests.HistorialRechazaLimitesNoAcotados(limite: 1001) | Passed | 0.0004 |
| Trackfast.Mapa.Tests | SeguimientoServiceTests.RepartidorAjenoNoPuedeGuardarPosiciones | Passed | 0.0102 |
| Trackfast.Mapa.Tests | SeguimientoServiceTests.RepartidorAsignadoGuardaCoordenadasEnGeoJson | Passed | 0.0051 |
| Trackfast.Mapa.Tests | SeguimientoServiceTests.SeguimientoPublicoNoExponePosicionesCaducadas | Passed | 0.0022 |
| Trackfast.Mapa.Tests | SeguimientoServiceTests.SeguimientoPublicoOcultaEntregasNoActivas(estado: "Asignada") | Passed | 0.0003 |
| Trackfast.Mapa.Tests | SeguimientoServiceTests.SeguimientoPublicoOcultaEntregasNoActivas(estado: "Cancelada") | Passed | 0.0002 |
| Trackfast.Mapa.Tests | SeguimientoServiceTests.SeguimientoPublicoOcultaEntregasNoActivas(estado: "Completada") | Passed | 0.0346 |
| Trackfast.Mapa.Tests | UbicacionServiceTests.CapturaFuturaSeRechaza | Passed | 0.0008 |
| Trackfast.Mapa.Tests | UbicacionServiceTests.ClienteNoVeUbicacionFueraDeEntregaActiva(estado: "Asignada") | Passed | 0.0003 |
| Trackfast.Mapa.Tests | UbicacionServiceTests.ClienteNoVeUbicacionFueraDeEntregaActiva(estado: "Cancelada") | Passed | 0.0005 |
| Trackfast.Mapa.Tests | UbicacionServiceTests.ClienteNoVeUbicacionFueraDeEntregaActiva(estado: "Completada") | Passed | 0.0000 |
| Trackfast.Mapa.Tests | UbicacionServiceTests.ClienteVeUbicacionSoloMientrasSuEntregaEstaActiva(estado: "En progreso") | Passed | 0.0003 |
| Trackfast.Mapa.Tests | UbicacionServiceTests.ClienteVeUbicacionSoloMientrasSuEntregaEstaActiva(estado: "Retrasada") | Passed | 0.0006 |
| Trackfast.Mapa.Tests | UbicacionServiceTests.CoordenadasInvalidasSeRechazan(latitud: -2, longitud: -181) | Passed | 0.0000 |
| Trackfast.Mapa.Tests | UbicacionServiceTests.CoordenadasInvalidasSeRechazan(latitud: -2, longitud: 181) | Passed | 0.0000 |
| Trackfast.Mapa.Tests | UbicacionServiceTests.CoordenadasInvalidasSeRechazan(latitud: -91, longitud: -78) | Passed | 0.0005 |
| Trackfast.Mapa.Tests | UbicacionServiceTests.CoordenadasInvalidasSeRechazan(latitud: 91, longitud: -78) | Passed | 0.0000 |
| Trackfast.Mapa.Tests | UbicacionServiceTests.CoordenadasInvalidasSeRechazan(latitud: NaN, longitud: -78) | Passed | 0.0005 |
| Trackfast.Mapa.Tests | UbicacionServiceTests.GeoJsonConservaOrdenLongitudLatitud | Passed | 0.0092 |
| Trackfast.Mapa.Tests | UbicacionServiceTests.PrecisionInvalidaSeRechaza(precision: -1) | Passed | 0.0130 |
| Trackfast.Mapa.Tests | UbicacionServiceTests.PrecisionInvalidaSeRechaza(precision: ∞) | Passed | 0.0004 |

