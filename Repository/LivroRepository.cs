using Domain;

namespace Repository;
public class LivroRepository : ILivroRepository
{
    private readonly DatabaseContext _context;

    public LivroRepository(DatabaseContext context)
    {
        _context = context;
    }

    public void AddLivro(Livro livro)
    {
        _context.Livros.Add(livro);
        _context.SaveChanges();
    }

    public IEnumerable<Livro> GetAllLivros()
    {
        return _context.Livros.ToList();
    }

    public Livro GetLivro(string isbn)
    {
        return _context.Livros.FirstOrDefault(l => l.isbn == isbn)!;
    }

    public bool UpdateLivro(string isbn, StatusLivro status)
    {
        if(_context.Livros is not null)
        {
            var livro = _context.Livros.FirstOrDefault(l => l.isbn == isbn);
            livro!.status = status;
            _context.Livros.Update(livro);
            _context.SaveChanges();
            return true;
        }
        
        return false;
    }
}

