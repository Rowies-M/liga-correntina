var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

Equipo[] equipos =
[
    new Equipo("camba-cua", "Camba Cuá FC"),
    new Equipo("mandiyu", "Deportivo Mandiyú"),
    new Equipo("boca-unidos", "Boca Unidos"),
    new Equipo("alvear", "Alvear"),
    new Equipo("curupay", "Curupay"),
    new Equipo("sportivo", "Sportivo"),
    new Equipo("river", "River Plate"),
    new Equipo("boca", "Boca Juniors"),
];

// Partidos en memoria: se reinician al reiniciar la API.
List<Partido> partidos =
[
    new(1, 1, "camba-cua", "river", 2, 1),
    new(2, 1, "mandiyu", "boca", 1, 1),
    new(3, 1, "boca-unidos", "alvear", 3, 0),
    new(4, 1, "curupay", "sportivo", 0, 2),
    new(5, 2, "river", "mandiyu", 0, 1),
    new(6, 2, "boca", "camba-cua", 2, 2),
    new(7, 2, "alvear", "curupay", 1, 0),
    new(8, 2, "sportivo", "boca-unidos", 1, 1),
    new(9, 3, "camba-cua", "mandiyu", null, null),
    new(10, 3, "boca-unidos", "river", null, null),
    new(11, 3, "boca", "alvear", null, null),
    new(12, 3, "sportivo", "curupay", null, null),
];

const int FechaMinima = 1;
const int GolesMinimos = 0;

app.MapGet("/equipos", () => equipos);

app.MapPost("/partidos", (Partido datos) =>
{
    var errores = ValidarPartido(datos);
    if (errores.Count > 0)
        return Results.ValidationProblem(errores);

    var partido = datos with { Id = partidos.Max(p => p.Id) + 1 };
    partidos.Add(partido);
    return Results.Created($"/partidos/{partido.Id}", partido);
});

app.MapGet("/equipos/{id}/partidos", (string id) =>
{
    if (!ExisteEquipo(id))
        return Results.NotFound();

    var delEquipo = partidos
        .Where(p => p.Local == id || p.Visitante == id)
        .OrderBy(p => p.Fecha)
        .ThenBy(p => p.Id)
        .ToList();
    return Results.Ok(delEquipo);
});

app.Run();

bool ExisteEquipo(string? id) => equipos.Any(e => e.Id == id);

// null >= 0 es false: un gol faltante cae en la misma validación que uno negativo.
bool EsGolValido(int? goles) => goles >= GolesMinimos;

Dictionary<string, string[]> ValidarPartido(Partido partido)
{
    var errores = new Dictionary<string, string[]>();
    if (!ExisteEquipo(partido.Local))
        errores["local"] = ["El equipo local no existe."];
    if (!ExisteEquipo(partido.Visitante))
        errores["visitante"] = ["El equipo visitante no existe."];
    if (partido.Local == partido.Visitante)
        errores["equipos"] = ["Local y visitante deben ser distintos."];
    if (!EsGolValido(partido.GolesLocal))
        errores["golesLocal"] = ["Los goles del local son obligatorios y no pueden ser negativos."];
    if (!EsGolValido(partido.GolesVisitante))
        errores["golesVisitante"] = ["Los goles del visitante son obligatorios y no pueden ser negativos."];
    if (partido.Fecha < FechaMinima)
        errores["fecha"] = ["La fecha debe ser 1 o mayor."];
    return errores;
}

public record Equipo(string Id, string Nombre);

public record Partido(int Id, int Fecha, string Local, string Visitante, int? GolesLocal, int? GolesVisitante);

public partial class Program;
