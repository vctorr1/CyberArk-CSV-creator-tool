using System.IO;
using System.Text.Json;
using CyberArkCsvGenerator.Application.Abstractions;
using CyberArkCsvGenerator.Domain.Models;
using CyberArkCsvGenerator.Infrastructure.Options;

namespace CyberArkCsvGenerator.Infrastructure.Services;

public sealed class ProtectedUserCatalogRepository : IUserCatalogRepository
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true
    };

    private readonly IProtectedStorageService protectedStorageService;
    private readonly ApplicationOptions options;

    public ProtectedUserCatalogRepository(IProtectedStorageService protectedStorageService, ApplicationOptions options)
    {
        this.protectedStorageService = protectedStorageService;
        this.options = options;
    }

    public async Task<UserCatalogOverrides> GetAsync(CancellationToken cancellationToken = default)
    {
        var path = GetStoragePath();
        if (!File.Exists(path))
        {
            return new UserCatalogOverrides();
        }

        var encrypted = await File.ReadAllBytesAsync(path, cancellationToken).ConfigureAwait(false);
        var json = protectedStorageService.Unprotect(encrypted);
        return JsonSerializer.Deserialize<UserCatalogOverrides>(json, SerializerOptions) ?? new UserCatalogOverrides();
    }

    public async Task SaveAsync(UserCatalogOverrides overrides, CancellationToken cancellationToken = default)
    {
        var path = GetStoragePath();
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        var json = JsonSerializer.SerializeToUtf8Bytes(overrides, SerializerOptions);
        var encrypted = protectedStorageService.Protect(json);
        await File.WriteAllBytesAsync(path, encrypted, cancellationToken).ConfigureAwait(false);
    }

    private string GetStoragePath()
    {
        var baseFolder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        return Path.Combine(baseFolder, options.StorageFolderName, options.UserCatalogFileName);
    }
}
