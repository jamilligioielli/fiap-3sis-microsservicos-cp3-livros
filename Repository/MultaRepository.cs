using Domain;
using Microsoft.EntityFrameworkCore;

namespace Repository;
public class MultaRepository : IMultaRepository
{
    private readonly DatabaseContext _context;

    public MultaRepository(DatabaseContext context)
    {
        _context = context;
    }
    public void AddMulta(Multa multa)
    {
        _context.Multas.Add(multa);
        _context.SaveChanges();
    }

    public IEnumerable<Multa> GetAllMultas()
    {
        return _context.Multas.ToList();
    }

    public IEnumerable<Multa> GetMultasPendentesEmprestimo(int idEmprestimo)
    {
        return _context.Multas
            .Where(m => m.idEmprestimo == idEmprestimo && m.status == StatusMulta.PENDENTE)
            .ToList();
    }

    public bool UpdateMultaStatus(int idEmprestimo, StatusMulta status)
    {
        if (_context.Multas is not null)
        {
            var multa = _context.Multas.FirstOrDefault(m => m.idEmprestimo == idEmprestimo);
            multa!.status = status;
            _context.Multas.Update(multa);
            _context.SaveChanges();
            return true;
        }

        return false;
    }
}

