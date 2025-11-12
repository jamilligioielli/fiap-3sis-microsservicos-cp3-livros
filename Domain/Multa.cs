namespace Domain;

public enum StatusMulta
{
    PENDENTE,
    PAGA
}

public class Multa
{
    public int idEmprestimo;
    public double valorMulta;
    public StatusMulta status;
}
