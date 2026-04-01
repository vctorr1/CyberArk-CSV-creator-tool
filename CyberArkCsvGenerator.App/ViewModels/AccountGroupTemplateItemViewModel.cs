using CyberArkCsvGenerator.Domain.Models;

namespace CyberArkCsvGenerator.App.ViewModels;

public sealed class AccountGroupTemplateItemViewModel : ObservableObject
{
    private Action<AccountGroupTemplateItemViewModel>? removeAction;
    private string name = string.Empty;
    private string userNamePattern = string.Empty;
    private string accountNamePattern = "cuenta-{index}";
    private string safeName = string.Empty;
    private int accountsPerAsset = 1;
    private string defaultFieldsInline = string.Empty;

    public AccountGroupTemplateItemViewModel()
    {
        IncreaseAccountsCommand = new RelayCommand(() => AccountsPerAsset++);
        DecreaseAccountsCommand = new RelayCommand(() => AccountsPerAsset = Math.Max(1, AccountsPerAsset - 1));
        RemoveCommand = new RelayCommand(() => removeAction?.Invoke(this));
    }

    public Guid Id { get; init; } = Guid.NewGuid();
    public RelayCommand IncreaseAccountsCommand { get; }
    public RelayCommand DecreaseAccountsCommand { get; }
    public RelayCommand RemoveCommand { get; }

    public string Name
    {
        get => name;
        set
        {
            if (SetProperty(ref name, value))
            {
                RaisePropertyChanged(nameof(GroupSummary));
            }
        }
    }

    public string UserNamePattern
    {
        get => userNamePattern;
        set => SetProperty(ref userNamePattern, value);
    }

    public string AccountNamePattern
    {
        get => accountNamePattern;
        set => SetProperty(ref accountNamePattern, value);
    }

    public string SafeName
    {
        get => safeName;
        set
        {
            if (SetProperty(ref safeName, value))
            {
                RaisePropertyChanged(nameof(GroupSummary));
            }
        }
    }

    public int AccountsPerAsset
    {
        get => accountsPerAsset;
        set
        {
            if (SetProperty(ref accountsPerAsset, value))
            {
                RaisePropertyChanged(nameof(GroupSummary));
            }
        }
    }

    public string DefaultFieldsInline
    {
        get => defaultFieldsInline;
        set => SetProperty(ref defaultFieldsInline, value);
    }

    public string GroupSummary => $"{AccountsPerAsset} cuenta(s) por activo en safe {SafeName}";

    public void AttachActions(Action<AccountGroupTemplateItemViewModel> removeAction)
    {
        this.removeAction = removeAction;
        RemoveCommand.RaiseCanExecuteChanged();
    }

    public static AccountGroupTemplateItemViewModel FromModel(AccountGroupTemplate model)
    {
        return new AccountGroupTemplateItemViewModel
        {
            Id = model.Id,
            Name = model.Name,
            UserNamePattern = model.UserNamePattern,
            AccountNamePattern = string.IsNullOrWhiteSpace(model.AccountNamePattern) ? "cuenta-{index}" : model.AccountNamePattern,
            SafeName = model.SafeName,
            AccountsPerAsset = model.AccountsPerAsset,
            DefaultFieldsInline = string.Join("; ", model.DefaultFields.Select(pair => $"{pair.Key}={pair.Value}"))
        };
    }

    public AccountGroupTemplate ToModel()
    {
        return new AccountGroupTemplate
        {
            Id = Id,
            Name = Name.Trim(),
            UserNamePattern = UserNamePattern.Trim(),
            AccountNamePattern = string.IsNullOrWhiteSpace(AccountNamePattern) ? string.Empty : AccountNamePattern.Trim(),
            SafeName = SafeName.Trim(),
            AccountsPerAsset = AccountsPerAsset,
            DefaultFields = DictionaryParser.ParseInline(DefaultFieldsInline)
        };
    }
}
