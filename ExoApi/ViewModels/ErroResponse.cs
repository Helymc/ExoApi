namespace ExoApi.ViewModels
{
    /// <summary>
    /// Formato padrão das mensagens de erro retornadas pela API.
    /// </summary>
    public class ErroResponse
    {
        public int Status { get; set; }
        public string Mensagem { get; set; } = string.Empty;
        public string? Detalhe { get; set; }
    }
}
