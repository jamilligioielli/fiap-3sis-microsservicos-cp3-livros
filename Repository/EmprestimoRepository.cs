using Domain;

namespace Repository;
public class EmprestimoRepository : IEmprestimoRepository
{
    private readonly DatabaseContext _context;

    public EmprestimoRepository(DatabaseContext context)
    {
        _context = context;
    }
    public void AddEmprestimo(Emprestimo emprestimo)
    {
        _context.Emprestimos.Add(emprestimo);
        _context.SaveChanges();
    }

    public IEnumerable<Emprestimo> GetAllEmprestimos()
    {
        return _context.Emprestimos.ToList();
    }

    public IEnumerable<Emprestimo> GetEmprestimosAtrasados()
    {
        var emprestimos = _context.Emprestimos
            .Where(e => e.status == StatusEmprestimo.ATRASADO)
            .ToList();
        return emprestimos;
    }

    public IEnumerable<Emprestimo> GetEmprestimosAtivosUsuario(int idUsuario)
    {
        var emprestimos = _context.Emprestimos
            .Where(e => e.idUsuario == idUsuario && e.status == StatusEmprestimo.ATIVO)
            .ToList();
        return emprestimos;
    }

    public IEnumerable<Emprestimo> GetAllEmprestimosUsuario(int idUsuario)
    {
        var emprestimos = _context.Emprestimos
            .Where(e => e.idUsuario == idUsuario)
            .ToList();
        return emprestimos;
    }

    public bool UpdateEmprestimoStatus(int id, StatusEmprestimo status, DateTime? dataRealDevolucao = null)
    {
        if (_context.Emprestimos is not null)
        {
            var emprestimo = _context.Emprestimos.FirstOrDefault(e => e.id == id);
            emprestimo!.status = status;
            if (status == StatusEmprestimo.FINALIZADO)
                emprestimo!.dataRealDevolucao = dataRealDevolucao;
            _context.Emprestimos.Update(emprestimo);
            _context.SaveChanges();
            return true;
        }

        return false;
    }
}

