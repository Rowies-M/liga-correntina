using System.Net;
using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Liga.Api.Tests;

// Cada test crea su propia factory: los partidos viven en memoria y POST los modifica.
public class PartidosTests : IDisposable
{
    private readonly WebApplicationFactory<Program> _factory = new();

    public void Dispose() => _factory.Dispose();

    [Fact]
    public async Task CA1_carga_un_partido_y_le_asigna_el_id_13()
    {
        var cliente = _factory.CreateClient();
        var nuevo = new Partido(0, 4, "alvear", "river", 3, 1);

        var respuesta = await cliente.PostAsJsonAsync("/partidos", nuevo);

        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        var creado = await respuesta.Content.ReadFromJsonAsync<Partido>();
        Assert.Equal(new Partido(13, 4, "alvear", "river", 3, 1), creado);
    }

    [Theory]
    [InlineData("""{"fecha":4,"local":"san-lorenzo","visitante":"river","golesLocal":3,"golesVisitante":1}""")]
    [InlineData("""{"fecha":4,"local":"alvear","visitante":"san-lorenzo","golesLocal":3,"golesVisitante":1}""")]
    [InlineData("""{"fecha":4,"local":"alvear","visitante":"alvear","golesLocal":3,"golesVisitante":1}""")]
    [InlineData("""{"fecha":4,"local":"alvear","visitante":"river","golesLocal":-1,"golesVisitante":1}""")]
    [InlineData("""{"fecha":4,"local":"alvear","visitante":"river","golesLocal":3,"golesVisitante":-1}""")]
    [InlineData("""{"fecha":4,"local":"alvear","visitante":"river","golesVisitante":1}""")]
    [InlineData("""{"fecha":4,"local":"alvear","visitante":"river","golesLocal":3}""")]
    [InlineData("""{"fecha":0,"local":"alvear","visitante":"river","golesLocal":3,"golesVisitante":1}""")]
    public async Task CA2_rechaza_un_partido_invalido_con_400(string cuerpo)
    {
        var cliente = _factory.CreateClient();
        var contenido = new StringContent(cuerpo, Encoding.UTF8, "application/json");

        var respuesta = await cliente.PostAsync("/partidos", contenido);

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }

    [Fact]
    public async Task CA3_devuelve_los_partidos_de_camba_cua_ordenados_por_fecha()
    {
        var cliente = _factory.CreateClient();

        var respuesta = await cliente.GetAsync("/equipos/camba-cua/partidos");

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var partidos = await respuesta.Content.ReadFromJsonAsync<Partido[]>();
        Assert.Equal([1, 6, 9], partidos!.Select(p => p.Id));
        Assert.Null(partidos[2].GolesLocal);
        Assert.Null(partidos[2].GolesVisitante);
    }

    [Fact]
    public async Task CA4_responde_404_si_el_equipo_no_existe()
    {
        var cliente = _factory.CreateClient();

        var respuesta = await cliente.GetAsync("/equipos/san-lorenzo/partidos");

        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
    }
}
