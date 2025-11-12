using Domain;

namespace Repository;
public interface IEmprestimoRepository
{
    IEnumerable<Emprestimo> GetAllEmprestimos();

    IEnumerable<Emprestimo> GetEmprestimosAtrasados();

    IEnumerable<Emprestimo> GetEmprestimosAtivosUsuario(int idUsuario);
    IEnumerable<Emprestimo> GetAllEmprestimosUsuario(int idUsuario);
    void AddEmprestimo(Emprestimo emprestimo);

    bool UpdateEmprestimoStatus(int id, StatusEmprestimo status, DateTime? dataRealDevolucao = null);
}

