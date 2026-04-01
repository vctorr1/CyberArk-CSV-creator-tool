using CyberArkCsvGenerator.Domain.Models;

namespace CyberArkCsvGenerator.App.ViewModels;

public sealed class GeneratedAccountRowViewModel : ObservableObject
{
    private string assetAddress = string.Empty;
    private string platformId = string.Empty;
    private string safeName = string.Empty;
    private string userName = string.Empty;
    private string groupName = string.Empty;
    private string accountName = string.Empty;
    private string accountDescription = string.Empty;
    private string deviceType = string.Empty;
    private string automaticManagementEnabled = string.Empty;

    public Guid RowId { get; init; }

    public string AssetAddress
    {
        get => assetAddress;
        set => SetProperty(ref assetAddress, value);
    }

    public string PlatformId
    {
        get => platformId;
        set => SetProperty(ref platformId, value);
    }

    public string SafeName
    {
        get => safeName;
        set => SetProperty(ref safeName, value);
    }

    public string UserName
    {
        get => userName;
        set => SetProperty(ref userName, value);
    }

    public string GroupName
    {
        get => groupName;
        set => SetProperty(ref groupName, value);
    }

    public string AccountName
    {
        get => accountName;
        set => SetProperty(ref accountName, value);
    }

    public string AccountDescription
    {
        get => accountDescription;
        set => SetProperty(ref accountDescription, value);
    }

    public string DeviceType
    {
        get => deviceType;
        set => SetProperty(ref deviceType, value);
    }

    public string AutomaticManagementEnabled
    {
        get => automaticManagementEnabled;
        set => SetProperty(ref automaticManagementEnabled, value);
    }

    public Dictionary<string, string> ExtraFields { get; } = new(StringComparer.OrdinalIgnoreCase);

    public static GeneratedAccountRowViewModel FromModel(GeneratedAccountRow row)
    {
        var viewModel = new GeneratedAccountRowViewModel
        {
            RowId = row.RowId,
            AssetAddress = row.AssetAddress,
            PlatformId = row.PlatformId,
            SafeName = row.SafeName,
            UserName = row.UserName,
            GroupName = row.GroupName,
            AccountName = row.Fields.TryGetValue("accountName", out var accountName) ? accountName : string.Empty,
            AccountDescription = row.Fields.TryGetValue("accountDescription", out var accountDescription) ? accountDescription : string.Empty,
            DeviceType = row.Fields.TryGetValue("deviceType", out var deviceType) ? deviceType : string.Empty,
            AutomaticManagementEnabled = row.Fields.TryGetValue("automaticManagementEnabled", out var enabled) ? enabled : string.Empty
        };

        foreach (var field in row.Fields)
        {
            viewModel.ExtraFields[field.Key] = field.Value;
        }

        return viewModel;
    }

    public GeneratedAccountRow ToModel()
    {
        var fields = new Dictionary<string, string>(ExtraFields, StringComparer.OrdinalIgnoreCase);
        fields["deviceType"] = DeviceType;
        fields["automaticManagementEnabled"] = AutomaticManagementEnabled;

        if (string.IsNullOrWhiteSpace(AccountName))
        {
            fields.Remove("accountName");
        }
        else
        {
            fields["accountName"] = AccountName;
        }

        if (string.IsNullOrWhiteSpace(AccountDescription))
        {
            fields.Remove("accountDescription");
        }
        else
        {
            fields["accountDescription"] = AccountDescription.Trim();
        }

        return new GeneratedAccountRow
        {
            RowId = RowId,
            AssetAddress = AssetAddress.Trim(),
            PlatformId = PlatformId.Trim(),
            SafeName = SafeName.Trim(),
            UserName = UserName.Trim(),
            GroupName = GroupName.Trim(),
            Fields = fields
        };
    }
}
