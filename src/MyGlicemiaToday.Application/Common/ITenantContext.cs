namespace MyGlicemiaToday.Application.Common;

public interface ITenantContext
{
    Guid? UnidadeSaudeId { get; }
    bool PossuiTenant => UnidadeSaudeId.HasValue;
}
