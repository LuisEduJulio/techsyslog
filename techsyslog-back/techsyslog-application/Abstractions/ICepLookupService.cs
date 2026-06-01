namespace Techsyslog.Application.Abstractions;
public interface ICepLookupService
{
    Task<CepLookupResult?> LookupAsync(string zipCode, CancellationToken cancellationToken);
}