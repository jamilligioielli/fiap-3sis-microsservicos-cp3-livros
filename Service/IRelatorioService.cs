using Domain;

namespace Service;

public interface IRelatorioService
{
    IEnumerable<Livro> ListarLivrosMaisEmprestados();

    IEnumerable<Usuario> ListarUsuariosComMaisEmprestimos();

    IEnumerable<Emprestimo> ListarEmprestimosAtrasados();
}
