namespace Domain;

public enum Tipos
{
    ALUNO,
    PROFESSOR,
    FUNCIONARIO
}

public class Usuario
{
    public int id;
    public string nome;
    public string email;
    public Tipos tipo;
    public DateTime dataCadastro;
}

