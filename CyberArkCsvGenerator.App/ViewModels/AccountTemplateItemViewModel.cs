using System.Collections.ObjectModel;
using CyberArkCsvGenerator.Domain.Models;

namespace CyberArkCsvGenerator.App.ViewModels;

public sealed class AccountTemplateItemViewModel : ObservableObject
{
    private string name = string.Empty;
    private string platformId = string.Empty;
    private string description = string.Empty;
    private string commonFieldsText = string.Empty;

    public Guid Id { get; init; } = Guid.NewGuid();
    public ObservableCollection<AccountGroupTemplateItemViewModel> Groups { get; } = [];

    public string Name
    {
        get => name;
        set => SetProperty(ref name, value);
    }

    public string PlatformId
    {
        get => platformId;
        set => SetProperty(ref platformId, value);
    }

    public string Description
    {
        get => description;
        set => SetProperty(ref description, value);
    }

    public string CommonFieldsText
    {
        get => commonFieldsText;
        set => SetProperty(ref commonFieldsText, value);
    }

    public string TemplateSummary => Groups.Count == 0
        ? "Sin grupos configurados."
        : $"{Groups.Count} grupo(s), {Groups.Sum(group => group.AccountsPerAsset)} cuenta(s) por activo.";

    public static AccountTemplateItemViewModel FromModel(AccountTemplate model)
    {
        var viewModel = new AccountTemplateItemViewModel
        {
            Id = model.Id,
            Name = model.Name,
            PlatformId = model.PlatformId,
            Description = model.Description,
            CommonFieldsText = DictionaryParser.ToMultiline(model.CommonFields)
        };

        foreach (var group in model.Groups)
        {
            viewModel.Groups.Add(AccountGroupTemplateItemViewModel.FromModel(group));
        }

        return viewModel;
    }

    public AccountTemplate ToModel()
    {
        return new AccountTemplate
        {
            Id = Id,
            Name = Name.Trim(),
            PlatformId = PlatformId.Trim(),
            Description = Description.Trim(),
            CommonFields = DictionaryParser.ParseMultiline(CommonFieldsText),
            Groups = Groups.Select(group => group.ToModel()).ToList()
        };
    }
}
