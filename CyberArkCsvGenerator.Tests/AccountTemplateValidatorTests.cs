using CyberArkCsvGenerator.Domain.Models;
using CyberArkCsvGenerator.Domain.Services;

namespace CyberArkCsvGenerator.Tests;

public sealed class AccountTemplateValidatorTests
{
    [Fact]
    public void Validate_ReturnsErrors_ForMissingTemplateData()
    {
        var template = new AccountTemplate
        {
            Name = string.Empty,
            PlatformId = string.Empty,
            Groups =
            [
                new AccountGroupTemplate
                {
                    Name = string.Empty,
                    SafeName = string.Empty,
                    AccountsPerAsset = 0
                }
            ]
        };

        var result = AccountTemplateValidator.Validate(template);

        Assert.False(result.IsValid);
        Assert.Contains("Template name is required.", result.Errors);
        Assert.Contains("Platform is required.", result.Errors);
        Assert.Contains("Each account group must have a name.", result.Errors);
    }

    [Fact]
    public void ValidateGeneratedRows_Fails_WhenRequiredExportColumnIsMissing()
    {
        var rows = new[]
        {
            new GeneratedAccountRow
            {
                AssetAddress = "srv-01",
                PlatformId = "WinServerLocal",
                SafeName = "SAFE1",
                UserName = "adm_srv_1",
                GroupName = "admins"
            }
        };

        var profile = new CyberArkExportProfile
        {
            Columns =
            [
                new ExportColumnDefinition { Header = "Account Description", SourceKey = "accountDescription", Required = true }
            ]
        };

        var result = AccountTemplateValidator.ValidateGeneratedRows(rows, profile);

        Assert.False(result.IsValid);
        Assert.Contains("Row 1: Column 'Account Description' is required.", result.Errors);
    }
}
