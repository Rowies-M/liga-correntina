using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Liga.Api.Tests;

public class PartidosE2ETests : IDisposable
{
    private readonly WebApplicationFactory<Program> _factory = new();

    public void Dispose() => _factory.Dispose();

    [Fact]
    [Trait("Category", "E2E")]
    public async Task E2E_HU1_HU2_carga_un_resultado_y_lo_ve_al_consultar_el_equipo()
    {
        var cliente = _factory.CreateClient();
        var nuevo = new Partido(0, 4, "alvear", "river", 3, 1);

        var alta = await cliente.PostAsJsonAsync("/partidos", nuevo);
        alta.EnsureSuccessStatusCode();
        var partidos = await cliente.GetFromJsonAsync<Partido[]>("/equipos/alvear/partidos");

        Assert.Contains(new Partido(13, 4, "alvear", "river", 3, 1), partidos!);
    }
}
