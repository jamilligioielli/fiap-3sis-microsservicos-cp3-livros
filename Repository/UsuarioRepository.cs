using Domain;

namespace Repository;
public class UsuarioRepository : IUsuarioRepository
{
    private readonly DatabaseContext _context;

    public UsuarioRepository(DatabaseContext context)
    {
        _context = context;
    }
    public void AddUsuario(Usuario usuario)
    {
        _context.Usuarios.Add(usuario);
        _context.SaveChanges();
    }

    public IEnumerable<Usuario> GetAllUsuarios()
    {
        return _context.Usuarios.ToList();
    }

    public Usuario GetUsuario(int id)
    {
        return _context.Usuarios.FirstOrDefault(u => u.id == id)!;
    }
}

