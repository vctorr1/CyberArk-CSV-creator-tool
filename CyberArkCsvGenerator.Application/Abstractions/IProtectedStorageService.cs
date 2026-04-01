namespace CyberArkCsvGenerator.Application.Abstractions;

public interface IProtectedStorageService
{
    byte[] Protect(byte[] data);
    byte[] Unprotect(byte[] data);
}
