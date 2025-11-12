using Domain;

namespace Repository;
public interface IUsuarioRepository
{
    IEnumerable<Usuario> GetAllUsuarios();
    void AddUsuario(Usuario usuario);
}

