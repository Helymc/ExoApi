using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExoApi.Domains
{
    /// <summary>
    /// Entidade que representa a tabela Usuarios do banco ExoApi.
    /// Tipo: "Administrador" ou "Comum".
    /// </summary>
    [Table("Usuarios")]
    public class Usuario
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(120)]
        public string Senha { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Tipo { get; set; } = "Comum";
    }
}
