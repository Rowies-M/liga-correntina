# Plan: Resultados y partidos de un equipo

**Módulo:** dotnet
**Spec:** `spec.md`

## Archivo de código
- `dotnet/src/Liga.Api/Program.cs` (tests en `dotnet/tests/Liga.Api.Tests/PartidosTests.cs`)

## Enfoque
- `MapPost("/partidos")` recibe un `Partido` (record existente). Una función local `ValidarPartido` devuelve los errores; si hay, `Results.ValidationProblem`.
- Si es válido, se agrega a la lista con `id` = máximo + 1 (se ignora el `id` recibido) y se devuelve `Results.Created`.
- `MapGet("/equipos/{id}/partidos")`: `404` si el equipo no existe; si no, filtra por local o visitante y ordena por fecha e id.
- Sin modelos nuevos, sin mover `equipos` ni `partidos`, sin refactors.

## Estándares que aplican
- Endpoint ≤ 15 líneas, función ≤ 20, archivo ≤ 150. Constantes con nombre (`FechaMinima`, `GolesMinimos`).
- Tests `CA1_...`, Dado/Cuando/Entonces, `WebApplicationFactory<Program>`; E2E único con `[Trait("Category", "E2E")]`.
- Arquitectura de `dotnet.md`: endpoints en `Program.cs` mientras tenga 150 líneas o menos; validaciones en función local con nombre (`ValidarPartido`). La solución cumple el estándar, sin desvíos.

## Riesgos y casos borde
- Estado compartido: cada test crea su propia `WebApplicationFactory` para no depender del orden.
- CA-2 como `[Theory]` con un caso por validación.
- Campos faltantes en el cuerpo: `local`/`visitante` llegan `null`, goles `null`, `fecha` 0; los cubre `ValidarPartido`.
- Tamaño de `Program.cs`: hoy 41 líneas (referencia para el límite de 150).
