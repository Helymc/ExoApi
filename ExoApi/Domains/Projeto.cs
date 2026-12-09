using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExoApi.Domains
{
    /// <summary>
    /// Entidade que representa a tabela Projetos do banco ExoApi.
    /// </summary>
    [Table("Projetos")]
    public class Projeto
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O título do projeto é obrigatório.")]
        [StringLength(150, ErrorMessage = "O título deve ter no máximo 150 caracteres.")]
        public string Titulo { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "A descrição deve ter no máximo 500 caracteres.")]
        public string? Descricao { get; set; }

        [Required(ErrorMessage = "O status do projeto é obrigatório.")]
        [StringLength(50)]
        public string Status { get; set; } = "Em andamento";

        public DateTime? DataInicio { get; set; }

        [StringLength(200)]
        public string? Tecnologias { get; set; }
    }
}
