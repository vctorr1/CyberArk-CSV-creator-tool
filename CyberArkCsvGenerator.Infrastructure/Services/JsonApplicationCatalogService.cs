using System.Text.Json;
using System.IO;
using CyberArkCsvGenerator.Application.Abstractions;
using CyberArkCsvGenerator.Domain.Models;

namespace CyberArkCsvGenerator.Infrastructure.Services;

public sealed class JsonApplicationCatalogService : IApplicationCatalogService
{
    private readonly string configurationPath;

    public JsonApplicationCatalogService(string configurationPath)
    {
        this.configurationPath = configurationPath;
    }

    public async Task<ApplicationCatalog> GetAsync(CancellationToken cancellationToken = default)
    {
        await using var stream = File.OpenRead(configurationPath);
        using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken).ConfigureAwait(false);

        if (!document.RootElement.TryGetProperty("Catalog", out var catalogElement))
        {
            return new ApplicationCatalog();
        }

        var catalog = catalogElement.Deserialize<ApplicationCatalog>();
        return catalog ?? new ApplicationCatalog();
    }
}
