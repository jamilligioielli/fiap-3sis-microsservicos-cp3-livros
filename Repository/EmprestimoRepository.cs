using Domain;

namespace Repository;
public class EmprestimoRepository : IEmprestimoRepository
{
    public void AddEmprestimo(Emprestimo emprestimo)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Emprestimo> GetAllEmprestimos()
    {
        throw new NotImplementedException();
    }

    public bool UpdateEmprestimoStatus(int id, StatusEmprestimo status, DateTime? dataRealDevolucao = null)
    {
        throw new NotImplementedException();
    }
}

