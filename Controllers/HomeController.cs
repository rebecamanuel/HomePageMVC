using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using projetoNovo.Models;

namespace projetoNovo.Controllers;

public class HomeController : Controller
{
    private static readonly List<Produto> _produtos = ListaProdutos.ObterProdutos();
    private static int _proximoId = _produtos.Count > 0 ? _produtos.Max(p => p.Id) + 1 : 1;

    [HttpGet]
    public IActionResult Index(string? termo, bool verTodos = false)
    {
        List<Produto> produtosFiltrados = new List<Produto>();

        if (!string.IsNullOrWhiteSpace(termo))
        {
            foreach (var produto in _produtos)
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
            produtosFiltrados = _produtos;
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

    if (id > 0 && !_produtos.Any(p => p.Id == id))
    {
        produto.Id = id;
        if (id >= _proximoId)
        {
            _proximoId = id + 1;
        }
    }
    else
    {
        produto.Id = _proximoId++;
    }

    _produtos.Add(produto);

    return RedirectToAction("Index", new { verTodos = true });
}

[HttpGet]
public IActionResult Editar(int id)
{
    var produto = _produtos.FirstOrDefault(p => p.Id == id);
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

    var existente = _produtos.FirstOrDefault(p => p.Id == id);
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
    var produto = _produtos.FirstOrDefault(p => p.Id == id);
    if (produto == null)
    {
        return NotFound();
    }

    return View(produto);
}

[HttpPost, ActionName("Apagar")]
public IActionResult ConfirmarApagar(int id)
{
    var produto = _produtos.FirstOrDefault(p => p.Id == id);
    if (produto != null)
    {
        _produtos.Remove(produto);
    }

    return RedirectToAction("Index", new { verTodos = true });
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