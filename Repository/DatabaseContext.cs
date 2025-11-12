namespace Repository;
using Domain;
using Microsoft.EntityFrameworkCore;

public class DatabaseContext : DbContext
{
    public DatabaseContext(DbContextOptions<DatabaseContext> options): base(options)
    {

    }

    public DbSet<Livro> Livros { get; set; }

    public DbSet<Usuario> Usuarios { get; set; }

    public DbSet<Emprestimo> Emprestimos { get; set; }

    public DbSet<Multa> Multas { get; set; }
}
