using Gestion_Empleados.Api.Responses;
using System.Net;
using System.Text.Json;

namespace Gestion_Empleados.Api.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(
            RequestDelegate next,
            ILogger<ExceptionMiddleware> logger)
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
                _logger.LogError(
                    ex,
                    "Error inesperado. Método: {Method}, Ruta: {Path}",
                    context.Request.Method,
                    context.Request.Path
                );

                await HandleExceptionAsync(context);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context)
        {
            context.Response.Clear();
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";

            var respuesta = ApiResponse<object>.Failure(
                "Ocurrió un error interno en el servidor.",
                StatusCodes.Status500InternalServerError,
                new List<string>
                {
                    "Se produjo un error inesperado. Contacte al administrador del sistema."
                }
            );

            var opciones = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            var json = JsonSerializer.Serialize(respuesta, opciones);

            await context.Response.WriteAsync(json);
        }
    }

}
