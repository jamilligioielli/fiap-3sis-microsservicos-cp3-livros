using Domain;
using Repository;

namespace Service;

public class LivroUsuarioService : ILivroUsuarioService
{
    private readonly ILivroRepository _livroRepository;
    private readonly IUsuarioRepository _usuarioRepository;

    public LivroUsuarioService(ILivroRepository livroRepository, IUsuarioRepository usuarioRepository)
    {
        _livroRepository = livroRepository;
        _usuarioRepository = usuarioRepository;
    }

    public void AtualizarLivroStatus(string isbn, StatusLivro status)
    {
        var livro = _livroRepository.GetLivro(isbn);
        if(livro.status == StatusLivro.EMPRESTADO && status.Equals(StatusLivro.RESERVADO)) {
            throw new InvalidOperationException("Livro emprestado não pode ser reservado.");
        }
        _livroRepository.UpdateLivro(isbn, status);
    }

    public void CadastrarLivro(string isbn, string titulo, string autor, Categorias categoria, StatusLivro status)
    {
        var livro = new Livro
        {
            isbn = isbn,
            titulo = titulo,
            autor = autor,
            categoria = categoria,
            status = status,
            dataCadastro = DateTime.Now
        };

        _livroRepository.AddLivro(livro);
    }

    public void CadastrarUsuario(string nome, string email, Tipos tipoUsuario)
    {
        var newId = _usuarioRepository.GetAllUsuarios().Last().id++;
        var usuario = new Usuario
        {
            id = newId,
            nome = nome,
            email = email,
            tipo = tipoUsuario,
            dataCadastro = DateTime.Now
        };
        _usuarioRepository.AddUsuario(usuario);
    }
}
