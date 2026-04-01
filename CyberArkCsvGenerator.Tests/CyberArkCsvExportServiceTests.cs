using CyberArkCsvGenerator.Application.Services;
using CyberArkCsvGenerator.Domain.Models;

namespace CyberArkCsvGenerator.Tests;

public sealed class CyberArkCsvExportServiceTests
{
    private readonly CyberArkCsvExportService service = new();

    [Fact]
    public void BuildCsv_UsesDefaults_AndEscapesDelimitedValues()
    {
        var rows = new[]
        {
            new GeneratedAccountRow
            {
                AssetAddress = "srv-01",
                PlatformId = "WinServerLocal",
                SafeName = "SAFE1",
                UserName = "adm_srv_1",
                GroupName = "admins",
                Fields = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    ["accountDescription"] = "CHG-1001",
                    ["notes"] = "value,with,comma",
                    ["comment"] = "quoted \"value\""
                }
            }
        };

        var profile = new CyberArkExportProfile
        {
            Columns =
            [
                new ExportColumnDefinition { Header = "Address", SourceKey = "address", Required = true },
                new ExportColumnDefinition { Header = "Username", SourceKey = "username", Required = true },
                new ExportColumnDefinition { Header = "Description", SourceKey = "accountDescription", Required = true },
                new ExportColumnDefinition { Header = "Notes", SourceKey = "notes", Required = false },
                new ExportColumnDefinition { Header = "Comment", SourceKey = "comment", Required = false },
                new ExportColumnDefinition { Header = "Extra", SourceKey = "extra", DefaultValue = "fallback", Required = false }
            ]
        };

        var csv = service.BuildCsv(rows, profile);

        var lines = csv.TrimEnd().Split(Environment.NewLine);
        Assert.Equal("Address,Username,Description,Notes,Comment,Extra", lines[0]);
        Assert.Equal("srv-01,adm_srv_1,CHG-1001,\"value,with,comma\",\"quoted \"\"value\"\"\",fallback", lines[1]);
    }
}
