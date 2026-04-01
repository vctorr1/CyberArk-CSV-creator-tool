using CyberArkCsvGenerator.Domain.Models;

namespace CyberArkCsvGenerator.Infrastructure.Services;

internal static class DefaultTemplatesFactory
{
    public static IReadOnlyList<AccountTemplate> Create()
    {
        return
        [
            new AccountTemplate
            {
                Name = "Windows Standard",
                PlatformId = "WinServerLocal",
                Description = "Default onboarding template for Windows servers.",
                CommonFields = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    ["address"] = "{asset}",
                    ["platformId"] = "WinServerLocal",
                    ["automaticManagementEnabled"] = "Yes"
                },
                Groups =
                [
                    new AccountGroupTemplate
                    {
                        Name = "adm",
                        UserNamePattern = "adm_{asset}_{index}",
                        AccountNamePattern = "cuenta-{index}",
                        SafeName = "SAFE_WINDOWS_ADMIN",
                        AccountsPerAsset = 1,
                        DefaultFields = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                        {
                            ["deviceType"] = "Windows"
                        }
                    },
                    new AccountGroupTemplate
                    {
                        Name = "svc",
                        UserNamePattern = "svc_{asset}_{index}",
                        AccountNamePattern = "cuenta-{index}",
                        SafeName = "SAFE_WINDOWS_SERVICE",
                        AccountsPerAsset = 1,
                        DefaultFields = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                        {
                            ["deviceType"] = "Windows"
                        }
                    }
                ]
            },
            new AccountTemplate
            {
                Name = "Unix Standard",
                PlatformId = "UnixSSH",
                Description = "Default onboarding template for Unix hosts.",
                CommonFields = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    ["address"] = "{asset}",
                    ["platformId"] = "UnixSSH",
                    ["automaticManagementEnabled"] = "Yes"
                },
                Groups =
                [
                    new AccountGroupTemplate
                    {
                        Name = "rootadm",
                        UserNamePattern = "rootadm_{asset}_{index}",
                        AccountNamePattern = "cuenta-{index}",
                        SafeName = "SAFE_UNIX_ROOT",
                        AccountsPerAsset = 1,
                        DefaultFields = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                        {
                            ["deviceType"] = "Unix"
                        }
                    }
                ]
            }
        ];
    }
}
