using System.Text.Json;
using System.IO;
using CyberArkCsvGenerator.Application.Abstractions;
using CyberArkCsvGenerator.Domain.Models;
using CyberArkCsvGenerator.Infrastructure.Options;

namespace CyberArkCsvGenerator.Infrastructure.Services;

public sealed class ProtectedTemplateRepository : ITemplateRepository
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true
    };

    private readonly IProtectedStorageService protectedStorageService;
    private readonly ApplicationOptions options;

    public ProtectedTemplateRepository(
        IProtectedStorageService protectedStorageService,
        ApplicationOptions options)
    {
        this.protectedStorageService = protectedStorageService;
        this.options = options;
    }

    public async Task<IReadOnlyList<AccountTemplate>> GetTemplatesAsync(CancellationToken cancellationToken = default)
    {
        var path = GetStoragePath();
        if (!File.Exists(path))
        {
            return DefaultTemplatesFactory.Create();
        }

        var encrypted = await File.ReadAllBytesAsync(path, cancellationToken).ConfigureAwait(false);
        var json = protectedStorageService.Unprotect(encrypted);
        var catalog = JsonSerializer.Deserialize<TemplateCatalog>(json, SerializerOptions);
        return catalog?.Templates ?? [];
    }

    public async Task SaveTemplatesAsync(IReadOnlyCollection<AccountTemplate> templates, CancellationToken cancellationToken = default)
    {
        var path = GetStoragePath();
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        var payload = new TemplateCatalog
        {
            Templates = templates.ToList()
        };

        var json = JsonSerializer.SerializeToUtf8Bytes(payload, SerializerOptions);
        var encrypted = protectedStorageService.Protect(json);
        await File.WriteAllBytesAsync(path, encrypted, cancellationToken).ConfigureAwait(false);
    }

    private string GetStoragePath()
    {
        var baseFolder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        return Path.Combine(baseFolder, options.StorageFolderName, options.TemplateFileName);
    }
}
