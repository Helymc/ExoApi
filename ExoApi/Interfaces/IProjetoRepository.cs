using ExoApi.Domains;

namespace ExoApi.Interfaces
{
    public interface IProjetoRepository
    {
        List<Projeto> Listar();
        Projeto? BuscarPorId(int id);
        Projeto Cadastrar(Projeto projeto);
        bool Atualizar(int id, Projeto projeto);
        bool Deletar(int id);
    }
}
