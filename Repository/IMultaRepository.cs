using Domain;

namespace Repository;
public interface IMultaRepository
{
    IEnumerable<Multa> GetAllMultas();
    void AddMulta(Multa multa);
    
    bool UpdateMultaStatus(int idEmprestimo, StatusMulta status);
    IEnumerable<Multa> GetMultasPendentesEmprestimo(int idEmprestimo);
}

