using ExoApi.Domains;

namespace ExoApi.Interfaces
{
    public interface IUsuarioRepository
    {
        Usuario? Login(string email, string senha);
    }
}
