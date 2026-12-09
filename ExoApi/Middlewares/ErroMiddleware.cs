using System.Text.Json;
using ExoApi.ViewModels;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ExoApi.Middlewares
{
    /// <summary>
    /// Captura exceções não tratadas em qualquer ponto da API e devolve
    /// uma resposta JSON padronizada com o código HTTP adequado.
    /// </summary>
    public class ErroMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ErroMiddleware> _logger;

        public ErroMiddleware(RequestDelegate next, ILogger<ErroMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro não tratado na requisição {Path}", context.Request.Path);

                int status = ex switch
                {
                    ArgumentException => StatusCodes.Status400BadRequest,
                    KeyNotFoundException => StatusCodes.Status404NotFound,
                    DbUpdateException => StatusCodes.Status409Conflict,
                    SqlException => StatusCodes.Status503ServiceUnavailable,
                    _ => StatusCodes.Status500InternalServerError
                };

                var resposta = new ErroResponse
                {
                    Status = status,
                    Mensagem = status switch
                    {
                        400 => "Requisição inválida.",
                        404 => "Recurso não encontrado.",
                        409 => "Não foi possível gravar os dados no banco.",
                        503 => "Banco de dados indisponível.",
                        _ => "Erro interno no servidor."
                    },
                    Detalhe = ex.Message
                };

                context.Response.StatusCode = status;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync(JsonSerializer.Serialize(resposta,
                    new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }));
            }
        }
    }
}
