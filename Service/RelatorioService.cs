using Domain;
using Repository;

namespace Service;

public class RelatorioService : IRelatorioService
{
    private readonly IEmprestimoRepository _emprestimoRepository;
    private readonly ILivroRepository _livroRepository;
    private readonly IUsuarioRepository _usuarioRepository;

    public RelatorioService(IEmprestimoRepository emprestimoRepository, ILivroRepository livroRepository, IUsuarioRepository usuarioRepository)
    {
        _emprestimoRepository = emprestimoRepository;
        _livroRepository = livroRepository;
        _usuarioRepository = usuarioRepository;
    }
    public IEnumerable<Emprestimo> ListarEmprestimosAtrasados()
    {
        return _emprestimoRepository.GetEmprestimosAtrasados();
    }

    public IEnumerable<Livro> ListarLivrosMaisEmprestados()
    {
        var emprestimos = _emprestimoRepository.GetAllEmprestimos();
        var livroEmprestimoCount = emprestimos
            .GroupBy(e => e.isbnLivro)
            .Select(g => new { Isbn = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .ToList();

        var livrosMaisEmprestados = new List<Livro>();

        foreach (var item in livroEmprestimoCount)
        {
            var livro = _livroRepository.GetLivro(item.Isbn);
            livrosMaisEmprestados.Add(livro);
        }
        return livrosMaisEmprestados;
    }   

    public IEnumerable<Usuario> ListarUsuariosComMaisEmprestimos()
    {
        var emprestimos = _emprestimoRepository.GetAllEmprestimos();
        var count = emprestimos
            .GroupBy(e => e.idUsuario)
            .Select(g => new { IdUsuario = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .ToList();

        var usuariosMaisEmprestimos = new List<Usuario>();

        foreach (var item in count)
        {
            var usuario = _usuarioRepository.GetUsuario(item.IdUsuario);
            usuariosMaisEmprestimos.Add(usuario);
        }
        return usuariosMaisEmprestimos;
    }
}
