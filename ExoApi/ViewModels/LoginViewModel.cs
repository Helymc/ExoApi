using System.ComponentModel.DataAnnotations;

namespace ExoApi.ViewModels
{
    /// <summary>
    /// Dados enviados no corpo da requisição de login.
    /// </summary>
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Informe o e-mail.")]
        [EmailAddress(ErrorMessage = "E-mail inválido.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe a senha.")]
        public string Senha { get; set; } = string.Empty;
    }
}
