namespace CyberArkCsvGenerator.Application.Abstractions;

public interface IFileDialogService
{
    string? OpenFile(string filter);
    string? SaveFile(string filter, string defaultFileName);
}
