using Domain;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Service;

namespace Controllers;

[Route("api/[controller]")]
[ApiController]
public class LivroUsuarioController : ControllerBase
{
    private readonly ILivroUsuarioService _livroUsuarioService;
    private readonly ILogger<LivroUsuarioController> _logger;

    public LivroUsuarioController(ILivroUsuarioService livroUsuarioService, ILogger<LivroUsuarioController> logger)
    {
        _livroUsuarioService = livroUsuarioService;
        _logger = logger;
    }

    [HttpPost]
    public IActionResult CadastrarLivro([FromBody] LivroDTO livro)
    {
        try
        {
            var categoria = Enum.Parse<Categorias>(livro.categoria, true);
            var status = Enum.Parse<StatusLivro>(livro.status, true);
            _livroUsuarioService.CadastrarLivro(livro.isbn, livro.titulo, livro.autor, categoria, status);
            return Ok("Livro cadastrado com sucesso.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao cadastrar livro");
            return StatusCode(500, "Erro interno do servidor ao cadastrar livro");
        }
    }
}
