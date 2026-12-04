using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using projetoNovo.Data;
using projetoNovo.Models;

namespace projetoNovo.Controllers;

public class HomeController : Controller
{
    [HttpGet]
    public IActionResult Index(string? termo, bool verTodos = false)
    {
        List<Produto> produtosFiltrados = new List<Produto>();

        if (termo != null && termo != "")
        {
            foreach (var produto in DadosProdutos.Produtos)
            {
                if (produto.Nome != null &&
                    produto.Nome.Contains(termo, StringComparison.OrdinalIgnoreCase))
                {
                    produtosFiltrados.Add(produto);
                }
            }
        }
        else
        {
            produtosFiltrados = DadosProdutos.Produtos;
        }

        return View(produtosFiltrados);
    }

    // /Home/Criar (GET)
    [HttpGet]
    public IActionResult Criar()
    {
        return View();
    }

    // /Home/Criar (POST)
    [HttpPost]
    [ActionName("Criar")]
    public IActionResult CriarConfirmar(int id, Produto produto)
    {
        if (!ModelState.IsValid)
        {
            return View(produto);
        }

        produto.Id = DadosProdutos.GerarProximoId(id);
        DadosProdutos.Produtos.Add(produto);

        return RedirectToAction("Index", new { verTodos = true });
    }

    [HttpGet]
    public IActionResult Editar(int id)
    {
        var produto = DadosProdutos.Produtos.FirstOrDefault(p => p.Id == id);
        if (produto == null)
        {
            return NotFound();
        }

        return View(produto);
    }

    [HttpPost]
    public IActionResult Editar(int id, Produto produtoAtualizado)
    {
        if (id != produtoAtualizado.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(produtoAtualizado);
        }

        var existente = DadosProdutos.Produtos.FirstOrDefault(p => p.Id == id);
        if (existente == null)
        {
            return NotFound();
        }

        existente.Nome = produtoAtualizado.Nome;
        existente.Preco = produtoAtualizado.Preco;

        return RedirectToAction("Index", new { verTodos = true });
    }

    [HttpGet]
    public IActionResult Apagar(int id)
    {
        var produto = DadosProdutos.Produtos.FirstOrDefault(p => p.Id == id);
        if (produto == null)
        {
            return NotFound();
        }

        return View(produto);
    }

    [HttpPost, ActionName("Apagar")]
    public IActionResult ConfirmarApagar(int id)
    {
        var produto = DadosProdutos.Produtos.FirstOrDefault(p => p.Id == id);
        if (produto != null)
        {
            DadosProdutos.Produtos.Remove(produto);
        }

        return RedirectToAction("Index", new { verTodos = true });
    }

    // ================= API PRODUTOS DENTRO DO HOMECONTROLLER =================

    // GET: api/produtos
    [HttpGet("api/produtos")]
    public IActionResult ApiGetTodos()
    {
        return Ok(DadosProdutos.Produtos);
    }

    // GET: api/produtos/1
    [HttpGet("api/produtos/{id}")]
    public IActionResult ApiGetPorId(int id)
    {
        var produto = DadosProdutos.Produtos.FirstOrDefault(p => p.Id == id);

        if (produto == null)
        {
            return NotFound();
        }

        return Ok(produto);
    }

    // POST: api/produtos
    [HttpPost("api/produtos")]
    public IActionResult ApiCriar([FromBody] Produto produto)
    {
        if (produto == null || produto.Nome == null || produto.Nome == "")
        {
            return BadRequest("O nome é obrigatório.");
        }

        produto.Id = DadosProdutos.GerarProximoId(produto.Id);
        DadosProdutos.Produtos.Add(produto);

        return Created($"/api/produtos/{produto.Id}", produto);
    }

    // PUT: api/produtos/4
    [HttpPut("api/produtos/{id}")]
    public IActionResult ApiAtualizar(int id, [FromBody] Produto produtoAtualizado)
    {
        if (produtoAtualizado == null || produtoAtualizado.Nome == null || produtoAtualizado.Nome == "")
        {
            return BadRequest("O nome é obrigatório.");
        }

        var existente = DadosProdutos.Produtos.FirstOrDefault(p => p.Id == id);

        if (existente == null)
        {
            return NotFound();
        }

        existente.Nome = produtoAtualizado.Nome;
        existente.Preco = produtoAtualizado.Preco;

        return Ok(existente);
    }

    // DELETE: api/produtos/4
    [HttpDelete("api/produtos/{id}")]
    public IActionResult ApiApagar(int id)
    {
        var produto = DadosProdutos.Produtos.FirstOrDefault(p => p.Id == id);

        if (produto == null)
        {
            return NotFound();
        }

        DadosProdutos.Produtos.Remove(produto);

        return NoContent();
    }

    public IActionResult Mulheres()
    {
        return View();
    }

    public IActionResult Areas()
    {
        return View();
    }

    public IActionResult Futuro()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}