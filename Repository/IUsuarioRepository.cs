using Domain;

namespace Repository;
public interface IUsuarioRepository
{
    IEnumerable<Usuario> GetAllUsuarios();
    Usuario GetUsuario(int id);
    void AddUsuario(Usuario usuario);
}

