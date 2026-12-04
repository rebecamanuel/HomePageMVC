using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace projetoNovo.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class PokeController : ControllerBase
{
    private readonly IHttpClientFactory _httpClientFactory;

    public PokeController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    // GET: api/poke/random
    [HttpGet("random")]
    public async Task<IActionResult> GetRandom()
    {
        var client = _httpClientFactory.CreateClient();

        int idAleatorio = Random.Shared.Next(1, 1026);
        string url = $"https://pokeapi.co/api/v2/pokemon/{idAleatorio}";

        var resposta = await client.GetAsync(url);
        if (!resposta.IsSuccessStatusCode)
        {
            return BadRequest("Não foi possível obter dados da PokeAPI.");
        }

        string jsonTexto = await resposta.Content.ReadAsStringAsync();
        using JsonDocument doc = JsonDocument.Parse(jsonTexto);
        var raiz = doc.RootElement;

        string nome = raiz.GetProperty("name").GetString() ?? "";
        int id = raiz.GetProperty("id").GetInt32();
        string tipo = raiz.GetProperty("types")[0]
            .GetProperty("type")
            .GetProperty("name")
            .GetString() ?? "";

        var resultado = new
        {
            Id = id,
            Nome = nome,
            Tipo = tipo
        };

        return Ok(resultado);
    }
}