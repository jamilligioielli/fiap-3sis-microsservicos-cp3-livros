namespace Service;

public interface IEmprestimoService
{
    void RealizarEmprestimo(string isbn, int idUsuario, DateTime dataPrevistaDevolucao);
    void RegistrarDevolucao(string isbn, int idUsuario);
}
