using CyberArkCsvGenerator.Domain.Models;

namespace CyberArkCsvGenerator.Application.Abstractions;

public interface IApplicationCatalogService
{
    Task<ApplicationCatalog> GetAsync(CancellationToken cancellationToken = default);
}
