namespace Domain;
public enum StatusEmprestimo
{
    ATIVO,
    FINALIZADO,
    ATRASADO
}

public class Emprestimo
{
    public int id;
    public string isbnLivro;
    public int idUsuario;
    public DateTime dataEmprestimo;
    public DateTime dataPrevistaDevolucao;
    public StatusEmprestimo status;
    public DateTime? dataRealDevolucao;
}
