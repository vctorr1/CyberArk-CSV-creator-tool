using CyberArkCsvGenerator.Application.Abstractions;
using Microsoft.Win32;

namespace CyberArkCsvGenerator.App.Services;

public sealed class FileDialogService : IFileDialogService
{
    public string? OpenFile(string filter)
    {
        var dialog = new OpenFileDialog
        {
            Filter = filter,
            CheckFileExists = true
        };

        return dialog.ShowDialog() == true ? dialog.FileName : null;
    }

    public string? SaveFile(string filter, string defaultFileName)
    {
        var dialog = new SaveFileDialog
        {
            Filter = filter,
            FileName = defaultFileName,
            AddExtension = true
        };

        return dialog.ShowDialog() == true ? dialog.FileName : null;
    }
}
