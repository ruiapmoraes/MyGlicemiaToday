using MyGlicemiaToday.Application.Common;

namespace MyGlicemiaToday.Api.Tenancy;

public sealed class HttpTenantContext : ITenantContext
{
    public Guid? UnidadeSaudeId { get; set; }
}
