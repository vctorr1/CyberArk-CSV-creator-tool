using System.Security.Cryptography;
using CyberArkCsvGenerator.Application.Abstractions;

namespace CyberArkCsvGenerator.Infrastructure.Services;

public sealed class DpapiProtectedStorageService : IProtectedStorageService
{
    private static readonly byte[] AdditionalEntropy = "CyberArkCsvGenerator.UserScope"u8.ToArray();

    public byte[] Protect(byte[] data)
    {
        return ProtectedData.Protect(data, AdditionalEntropy, DataProtectionScope.CurrentUser);
    }

    public byte[] Unprotect(byte[] data)
    {
        return ProtectedData.Unprotect(data, AdditionalEntropy, DataProtectionScope.CurrentUser);
    }
}
