using Domain;

namespace Repository;
public interface IEmprestimoRepository
{
    IEnumerable<Emprestimo> GetAllEmprestimos();
    void AddEmprestimo(Emprestimo emprestimo);

    bool UpdateEmprestimoStatus(int id, StatusEmprestimo status, DateTime? dataRealDevolucao = null);
}

