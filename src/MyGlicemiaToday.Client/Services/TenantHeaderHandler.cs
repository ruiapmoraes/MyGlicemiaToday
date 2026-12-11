namespace MyGlicemiaToday.Client.Services;

public sealed class TenantHeaderHandler(TenantState tenantState) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (tenantState.UnidadeAtual is { } unidade && !request.Headers.Contains("X-Tenant-Id"))
            request.Headers.Add("X-Tenant-Id", unidade.Id.ToString());

        return base.SendAsync(request, cancellationToken);
    }
}
