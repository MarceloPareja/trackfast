namespace ec.edu.espe.trackfast.Mapa;

public sealed class SeguimientoService(IUbicacionRepository repository, IContextoEntregaClient entregas, TimeProvider reloj)
{
    public async Task<Ubicacion> RegistrarAsync(Guid entrega, string empleado, RegistrarUbicacion dto, CancellationToken ct)
    {
        UbicacionService.Validar(dto, reloj.GetUtcNow());
        var contexto = await entregas.ConsultarAsync(entrega, ct);
        if (string.IsNullOrWhiteSpace(empleado) || empleado != contexto.CodigoEmpleado)
            throw new MapaException("El recorrido pertenece a otro repartidor.", 403);
        if (!UbicacionService.EsVisibleParaCliente(contexto)) throw new MapaException("La entrega no estÃ¡ activa.", 409);
        if (contexto.Inicio.HasValue && dto.Capturada < contexto.Inicio.Value)
            throw new MapaException("La captura es anterior a la entrega.");
        var posicion = new Ubicacion
        {
            Id = Guid.NewGuid().ToString(), EntregaRef = entrega.ToString(), RecorridoRef = contexto.IdRecorrido.ToString(),
            Punto = UbicacionService.CrearPunto(dto), Capturada = dto.Capturada.UtcDateTime, PrecisionMetros = dto.PrecisionMetros
        };
        await repository.GuardarAsync(posicion, ct);
        return posicion;
    }

    public async Task<IReadOnlyList<Ubicacion>> HistorialAsync(Guid entrega, DateTime? desde, int limite, CancellationToken ct)
    {
        if (limite is < 1 or > 1000) throw new MapaException("El lÃ­mite debe estar entre 1 y 1000.");
        await entregas.ConsultarAsync(entrega, ct);
        return await repository.LeerAsync(entrega.ToString(), desde?.ToUniversalTime(), limite, ct);
    }

    public async Task<SeguimientoPublico> PublicoAsync(string codigo, CancellationToken ct)
    {
        if (codigo.Length is < 32 or > 128 || !codigo.All(char.IsAsciiLetterOrDigit))
            throw new MapaException("CÃ³digo de rastreo invÃ¡lido.", 404);
        var contexto = await entregas.RastrearAsync(codigo, ct);
        if (!UbicacionService.EsVisibleParaCliente(contexto)) throw new MapaException("Seguimiento no disponible.", 404);
        var posiciones = await repository.LeerAsync(contexto.IdEntrega.ToString(), contexto.Inicio?.UtcDateTime, 1000, ct);
        var ultima = posiciones.LastOrDefault();
        if (ultima is null || ultima.Capturada < reloj.GetUtcNow().AddMinutes(-2).UtcDateTime)
            throw new MapaException("No hay una ubicaciÃ³n reciente.", 404);
        return new SeguimientoPublico
        {
            Punto = ultima.Punto, Capturada = ultima.Capturada, PrecisionMetros = ultima.PrecisionMetros,
            GeometriaCalculada = posiciones.Count < 2 ? null : new LineaGeoJson { Coordinates = posiciones.Select(x => x.Punto.Coordinates).ToArray() },
            Incidencias = contexto.Incidencias
        };
    }
}
