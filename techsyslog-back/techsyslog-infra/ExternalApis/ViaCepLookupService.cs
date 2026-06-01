using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using Techsyslog.Application.Abstractions;
using Techsyslog.Domain.ValueObjects;

namespace Techsyslog.Infra.ExternalApis;
public sealed class ViaCepLookupService(HttpClient httpClient, ILogger<ViaCepLookupService> logger)
    : ICepLookupService
{
    public async Task<CepLookupResult?> LookupAsync(string zipCode, CancellationToken cancellationToken)
    {
        var normalized = DeliveryAddress.NormalizeZipCode(zipCode);

        if (normalized.Length != 8)
            return null;

        try
        {
            var response = await httpClient.GetFromJsonAsync<ViaCepResponse>(
                $"{normalized}/json/",
                cancellationToken);

            if (response is null || response.Erro)
                return null;

            return new CepLookupResult(
                normalized,
                response.Logradouro ?? string.Empty,
                response.Bairro ?? string.Empty,
                response.Localidade ?? string.Empty,
                response.Uf ?? string.Empty);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "ViaCEP lookup failed for {ZipCode}", normalized);
            return null;
        }
    }
}