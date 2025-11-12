using Domain;

namespace Repository;
public interface ILivroRepository
{
    IEnumerable<Livro> GetAllLivros();
    void AddLivro(Livro livro);
    bool UpdateLivro(string isbn, StatusLivro status);

    Livro GetLivro(string isbn);
}

