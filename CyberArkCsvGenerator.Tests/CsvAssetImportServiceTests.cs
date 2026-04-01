using CyberArkCsvGenerator.Infrastructure.Services;

namespace CyberArkCsvGenerator.Tests;

public sealed class CsvAssetImportServiceTests : IDisposable
{
    private readonly string tempDirectory = Path.Combine(Path.GetTempPath(), "CyberArkCsvGenerator.Tests", Guid.NewGuid().ToString("N"));
    private readonly CsvAssetImportService service = new();

    [Fact]
    public async Task PreviewAsync_DetectsColumns_FromSemicolonSeparatedFile()
    {
        var filePath = await CreateFileAsync("name;server;owner\r\nrow1;srv-01;ops\r\nrow2;srv-02;sec");

        var result = await service.PreviewAsync(filePath);

        Assert.Equal(["Column 1", "Column 2", "Column 3"], result.Columns);
        Assert.Equal(["name", "server", "owner"], result.PreviewRows[0]);
        Assert.Equal(["row1", "srv-01", "ops"], result.PreviewRows[1]);
    }

    [Fact]
    public async Task ImportAsync_UsesRequestedColumn_AndSkipsBlankValues()
    {
        var filePath = await CreateFileAsync("app,srv-01\r\nblank,\r\napi,srv-03");

        var result = await service.ImportAsync(filePath, columnIndex: 1);

        Assert.Equal(
            new[] { "srv-01", "srv-03" }.AsEnumerable(),
            result.Assets.Select(asset => asset.Value));
        Assert.Equal(
            new int?[] { 1, 3 }.AsEnumerable(),
            result.Assets.Select(asset => asset.SourceLine));
    }

    private async Task<string> CreateFileAsync(string content)
    {
        Directory.CreateDirectory(tempDirectory);
        var path = Path.Combine(tempDirectory, $"{Guid.NewGuid():N}.csv");
        await File.WriteAllTextAsync(path, content);
        return path;
    }

    public void Dispose()
    {
        if (Directory.Exists(tempDirectory))
        {
            Directory.Delete(tempDirectory, recursive: true);
        }
    }
}
