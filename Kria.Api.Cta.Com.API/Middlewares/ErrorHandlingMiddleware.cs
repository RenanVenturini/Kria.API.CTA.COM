using Kria.Api.Cta.Com.LIB.Interface.DAO;
using Kria.Api.Cta.Com.LIB.Ultils.Log;
using Newtonsoft.Json;
using System.Net;

namespace Kria.Api.Cta.Com.Middlewares;

public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;
    private readonly ILogDao _logDao;
    private readonly ILogDisc _logDisc;
    private string _nomeClasse;
    private string _nomeMetodo;

    public ErrorHandlingMiddleware(RequestDelegate next,
        ILogger<ErrorHandlingMiddleware> logger,
        IServiceProvider serviceProvider)
    {
        _next = next;
        _logger = logger;

        using var scope = serviceProvider.CreateScope();
        _logDao = scope.ServiceProvider.GetRequiredService<ILogDao>();
        _logDisc = scope.ServiceProvider.GetRequiredService<ILogDisc>();
        
        _nomeClasse = string.Empty;
        _nomeMetodo = string.Empty;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ocorreu um erro inesperado.");
            LogErroAsync(context, ex);
            await HandleExceptionAsync(context, ex);
        }
    }

    private void LogErroAsync(HttpContext context, Exception ex)
    {
        SalvarLog(context, ex);
    }

    private void SalvarLog(HttpContext context, Exception ex)
    {
        PegarNomeEMetodoClasseError(ex);
        var requestBody = GerarTextoFormatadoErro(context, ex);
        _logDisc.Logar(requestBody, "ErrorHandlingMiddleware_SalvarLog");
        var _ = _logDao.InserirLog(requestBody ?? string.Empty, $"{_nomeClasse}::{_nomeMetodo}:Error", ((int)HttpStatusCode.InternalServerError).ToString(), 0, 1, "", 0);
    }

    private static string GerarTextoFormatadoErro(HttpContext context, Exception ex)
    {
        var erroCapturado = Environment.NewLine + " InnerException: " + ex.InnerException?.ToString() + Environment.NewLine + " Exception: " + ex.ToString();
        var requestBody = context.Items.TryGetValue("RequestBody", out var item)
            ? JsonConvert.SerializeObject(item) + erroCapturado
            : erroCapturado;
        return requestBody;
    }

    private void PegarNomeEMetodoClasseError(Exception ex)
    {
        _nomeClasse = ex.TargetSite?.DeclaringType?.Name ?? "ErrorHandlingMiddleware";
        _nomeMetodo = ex.TargetSite?.Name ?? "LogErro";
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var statusCode = HttpStatusCode.InternalServerError;
        var response = new
        {
            tipo = "https://tools.ietf.org/html/rfc7231#section-6.6.1",
            titulo = exception.Message,
            status = statusCode,
            mensagem = "Ocorreu um erro inesperado.",
            detalhe = exception.Message
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        return context.Response.WriteAsync(JsonConvert.SerializeObject(response));
    }
}
