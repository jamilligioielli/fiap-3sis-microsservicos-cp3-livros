using Domain;

namespace Service;

public interface ILivroUsuarioService
{
    void CadastrarUsuario(string nome, string email, Tipos tipoUsuario);

    void CadastrarLivro(string isbn, string titulo, string autor, Categorias categoria, StatusLivro status);

    void AtualizarLivroStatus(string isbn, StatusLivro status);
}
