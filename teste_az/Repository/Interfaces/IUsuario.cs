using teste_az.Model;

namespace teste_az.Repository.Interfaces
{
    public interface IUsuario
    {
        Task<Usuario> buscarPorId(int id);
        Task<Usuario> Adiconar(Usuario usuario);
    }
}
