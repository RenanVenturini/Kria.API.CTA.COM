using Kria.Api.Cta.Com.LIB.Entidades.Dto;
using Kria.Api.Cta.Com.LIB.Interface.BLL;
using Kria.Api.Cta.Com.LIB.Ultils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Oracle.ManagedDataAccess.Client;
using System.Data.Common;

namespace Kria.Api.Cta.Com.Controllers;

[ApiController]
[Route("health")]
[ApiExplorerSettings(IgnoreApi = true)] // não aparece no Swagger
public class HealthController : Controller
{
    private readonly FeatureFlags _flags;
    private readonly IConfiguration _cfg;

    public HealthController(FeatureFlags flags, IConfiguration cfg)
    {
        _flags = flags;
        _cfg = cfg;
    }

    [HttpGet("db")]
    public async Task<IActionResult> DbHealth([FromServices] DbConnection conn, [FromHeader(Name = "X-Health-Key")] string? key)
    {
        // Proteção: só responde quando flag ligada E header correto (se configurado)
        if (!_flags.EnableDbTest) return NotFound();
        var requiredKey = _flags.HealthKey;
        if (!string.IsNullOrEmpty(requiredKey) && !string.Equals(requiredKey, key))
            return Unauthorized(new { ok = false, error = "Missing/invalid X-Health-Key" });

        await conn.OpenAsync();
        await using var cmd = conn.CreateCommand();

        var provider = (_cfg["ConnectionStrings:Provider"] ?? "SqlServer").ToLowerInvariant();
        if (provider == "oracle")
        {
            cmd.CommandText = "select SYS_CONTEXT('USERENV','SERVICE_NAME') svc, SYS_CONTEXT('USERENV','DB_NAME') db from dual";
        }
        else
        {
            cmd.CommandText = "select DB_NAME() db, @@SERVICENAME svc";
        }

        await using var r = await cmd.ExecuteReaderAsync();
        await r.ReadAsync();

        return Ok(new
        {
            ok = true,
            provider,
            db = r["db"]?.ToString(),
            service = r["svc"]?.ToString()
        });
    }

}