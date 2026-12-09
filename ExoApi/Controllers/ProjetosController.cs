using ExoApi.Domains;
using ExoApi.Interfaces;
using ExoApi.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExoApi.Controllers
{
    /// <summary>
    /// Gerenciamento de projetos: consultar, cadastrar, atualizar e excluir.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class ProjetosController : ControllerBase
    {
        private readonly IProjetoRepository _projetoRepository;

        public ProjetosController(IProjetoRepository projetoRepository)
        {
            _projetoRepository = projetoRepository;
        }

        /// <summary>
        /// Lista todos os projetos (acesso público).
        /// </summary>
        /// <response code="200">Lista de projetos.</response>
        [HttpGet]
        [ProducesResponseType(typeof(List<Projeto>), StatusCodes.Status200OK)]
        public IActionResult Listar()
        {
            return Ok(_projetoRepository.Listar());
        }

        /// <summary>
        /// Busca um projeto pelo Id (acesso público).
        /// </summary>
        /// <param name="id">Id do projeto.</param>
        /// <response code="200">Projeto encontrado.</response>
        /// <response code="400">Id inválido.</response>
        /// <response code="404">Projeto não encontrado.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Projeto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status404NotFound)]
        public IActionResult BuscarPorId(int id)
        {
            if (id <= 0)
                return BadRequest(Erro(400, "O Id deve ser maior que zero."));

            var projeto = _projetoRepository.BuscarPorId(id);
            if (projeto == null)
                return NotFound(Erro(404, $"Projeto {id} não encontrado."));

            return Ok(projeto);
        }

        /// <summary>
        /// Cadastra um novo projeto (exige usuário autenticado).
        /// </summary>
        /// <remarks>
        /// Exemplo:
        ///
        ///     POST /api/Projetos
        ///     {
        ///       "titulo": "App de Estoque",
        ///       "descricao": "Controle de estoque da loja",
        ///       "status": "Em andamento",
        ///       "dataInicio": "2026-12-01",
        ///       "tecnologias": "C#, React"
        ///     }
        /// </remarks>
        /// <response code="201">Projeto criado.</response>
        /// <response code="400">Dados inválidos.</response>
        /// <response code="401">Token ausente ou inválido.</response>
        [Authorize]
        [HttpPost]
        [ProducesResponseType(typeof(Projeto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public IActionResult Cadastrar([FromBody] Projeto projeto)
        {
            if (string.IsNullOrWhiteSpace(projeto.Titulo))
                return BadRequest(Erro(400, "O título do projeto é obrigatório."));

            projeto.Id = 0; // o Id é gerado pelo banco (IDENTITY)
            var criado = _projetoRepository.Cadastrar(projeto);

            return CreatedAtAction(nameof(BuscarPorId), new { id = criado.Id }, criado);
        }

        /// <summary>
        /// Atualiza um projeto existente (exige usuário autenticado).
        /// </summary>
        /// <param name="id">Id do projeto.</param>
        /// <param name="projeto">Novos dados do projeto.</param>
        /// <response code="200">Projeto atualizado.</response>
        /// <response code="400">Dados inválidos.</response>
        /// <response code="401">Token ausente ou inválido.</response>
        /// <response code="404">Projeto não encontrado.</response>
        [Authorize]
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(Projeto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status404NotFound)]
        public IActionResult Atualizar(int id, [FromBody] Projeto projeto)
        {
            if (id <= 0)
                return BadRequest(Erro(400, "O Id deve ser maior que zero."));

            if (string.IsNullOrWhiteSpace(projeto.Titulo))
                return BadRequest(Erro(400, "O título do projeto é obrigatório."));

            if (!_projetoRepository.Atualizar(id, projeto))
                return NotFound(Erro(404, $"Projeto {id} não encontrado."));

            return Ok(_projetoRepository.BuscarPorId(id));
        }

        /// <summary>
        /// Exclui um projeto (somente usuários do tipo Administrador).
        /// </summary>
        /// <param name="id">Id do projeto.</param>
        /// <response code="204">Projeto excluído.</response>
        /// <response code="400">Id inválido.</response>
        /// <response code="401">Token ausente ou inválido.</response>
        /// <response code="403">Usuário sem permissão (não é Administrador).</response>
        /// <response code="404">Projeto não encontrado.</response>
        [Authorize(Roles = "Administrador")]
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status404NotFound)]
        public IActionResult Deletar(int id)
        {
            if (id <= 0)
                return BadRequest(Erro(400, "O Id deve ser maior que zero."));

            if (!_projetoRepository.Deletar(id))
                return NotFound(Erro(404, $"Projeto {id} não encontrado."));

            return NoContent();
        }

        private static ErroResponse Erro(int status, string mensagem) =>
            new ErroResponse { Status = status, Mensagem = mensagem };
    }
}
