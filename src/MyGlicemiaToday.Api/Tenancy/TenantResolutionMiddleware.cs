namespace MyGlicemiaToday.Api.Tenancy;

public sealed class TenantResolutionMiddleware(RequestDelegate next)
{
    public const string TenantHeaderName = "X-Tenant-Id";

    public async Task InvokeAsync(HttpContext context, HttpTenantContext tenantContext)
    {
        if (context.Request.Headers.TryGetValue(TenantHeaderName, out var values))
        {
            var raw = values.FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(raw))
            {
                if (!Guid.TryParse(raw, out var unidadeId) || unidadeId == Guid.Empty)
                {
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    await context.Response.WriteAsJsonAsync(new { error = "Header X-Tenant-Id inválido." });
                    return;
                }

                tenantContext.UnidadeSaudeId = unidadeId;
            }
        }

        await next(context);
    }
}
