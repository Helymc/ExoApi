using ExoApi.Contexts;
using ExoApi.Domains;
using ExoApi.Interfaces;

namespace ExoApi.Repositories
{
    /// <summary>
    /// Camada de acesso a dados dos projetos (CRUD via Entity Framework).
    /// </summary>
    public class ProjetoRepository : IProjetoRepository
    {
        private readonly ExoContext _context;

        public ProjetoRepository(ExoContext context)
        {
            _context = context;
        }

        public List<Projeto> Listar()
        {
            return _context.Projetos.OrderBy(p => p.Id).ToList();
        }

        public Projeto? BuscarPorId(int id)
        {
            return _context.Projetos.Find(id);
        }

        public Projeto Cadastrar(Projeto projeto)
        {
            _context.Projetos.Add(projeto);
            _context.SaveChanges();
            return projeto;
        }

        public bool Atualizar(int id, Projeto projeto)
        {
            Projeto? existente = _context.Projetos.Find(id);
            if (existente == null)
                return false;

            existente.Titulo = projeto.Titulo;
            existente.Descricao = projeto.Descricao;
            existente.Status = projeto.Status;
            existente.DataInicio = projeto.DataInicio;
            existente.Tecnologias = projeto.Tecnologias;

            _context.Projetos.Update(existente);
            _context.SaveChanges();
            return true;
        }

        public bool Deletar(int id)
        {
            Projeto? existente = _context.Projetos.Find(id);
            if (existente == null)
                return false;

            _context.Projetos.Remove(existente);
            _context.SaveChanges();
            return true;
        }
    }
}
