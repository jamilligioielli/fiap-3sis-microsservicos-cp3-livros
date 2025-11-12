namespace Domain;

public enum Categorias
{
    FICCAO,
    TECNICO,
    DIDATICO
}

public enum StatusLivro
{
    DISPONIVEL,
    EMPRESTADO,
    RESERVADO
}

public class Livro
{
    public string isbn;
    public string titulo;
    public string autor;
    public Categorias categoria;
    public StatusLivro status;
    public DateTime dataCadastro;
}
