using CyberArkCsvGenerator.Application.Services;
using CyberArkCsvGenerator.Domain.Models;

namespace CyberArkCsvGenerator.Tests;

public sealed class AccountGenerationServiceTests
{
    private readonly AccountGenerationService service = new();

    [Fact]
    public void Generate_CreatesDefaultAccountName_AndAppliesTemplatePlatform()
    {
        var group = new AccountGroupTemplate
        {
            Name = "admins",
            SafeName = "SAFE_WINDOWS",
            AccountsPerAsset = 2,
            UserNamePattern = "adm_{asset}_{index}"
        };

        var template = new AccountTemplate
        {
            Name = "Windows",
            PlatformId = "WinServerLocal",
            Groups = [group],
            CommonFields = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["address"] = "{asset}"
            }
        };

        var rows = service.Generate(new GenerationRequest
        {
            Assets = [AssetInput.Create("srv-01", AssetInputSource.Manual, 1)],
            Template = template
        });

        Assert.Equal(2, rows.Count);
        Assert.All(rows, row =>
        {
            Assert.Equal("WinServerLocal", row.PlatformId);
            Assert.Equal("SAFE_WINDOWS", row.SafeName);
        });
        Assert.Equal("cuenta-1", rows[0].Fields["accountName"]);
        Assert.Equal("cuenta-2", rows[1].Fields["accountName"]);
        Assert.Equal("adm_srv-01_1", rows[0].UserName);
    }

    [Fact]
    public void Generate_PrefersGroupPlatform_AndGroupOverrides()
    {
        var group = new AccountGroupTemplate
        {
            Id = Guid.NewGuid(),
            Name = "svc",
            SafeName = "SAFE_BASE",
            PlatformId = "UnixSSH",
            AccountsPerAsset = 1,
            UserNamePattern = "svc_{platform}_{index}",
            DefaultFields = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["deviceType"] = "{platform}"
            }
        };

        var template = new AccountTemplate
        {
            Name = "Mixed",
            PlatformId = "WinServerLocal",
            Groups = [group]
        };

        var rows = service.Generate(new GenerationRequest
        {
            Assets = [AssetInput.Create("srv-99", AssetInputSource.File, 10)],
            Template = template,
            Overrides = new GenerationProfileOverride
            {
                PlatformId = "IgnoredPlatform",
                GlobalSafeName = "SAFE_GLOBAL",
                GroupOverrides = new Dictionary<Guid, GroupOverride>
                {
                    [group.Id] = new()
                    {
                        SafeName = "SAFE_GROUP",
                        AccountsPerAsset = 2,
                        FieldOverrides = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                        {
                            ["accountDescription"] = "CHG-{asset}-{index}"
                        }
                    }
                }
            }
        });

        Assert.Equal(2, rows.Count);
        Assert.All(rows, row =>
        {
            Assert.Equal("UnixSSH", row.PlatformId);
            Assert.Equal("SAFE_GROUP", row.SafeName);
            Assert.Equal("UnixSSH", row.Fields["deviceType"]);
        });
        Assert.Equal("CHG-srv-99-1", rows[0].Fields["accountDescription"]);
        Assert.Equal("svc_UnixSSH_2", rows[1].UserName);
    }
}
