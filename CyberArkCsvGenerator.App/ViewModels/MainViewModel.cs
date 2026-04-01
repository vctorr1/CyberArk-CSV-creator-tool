using System.Collections.ObjectModel;
using System.Windows;
using CyberArkCsvGenerator.Application.Abstractions;
using CyberArkCsvGenerator.App.Services;
using CyberArkCsvGenerator.Domain.Models;
using CyberArkCsvGenerator.Domain.Services;

namespace CyberArkCsvGenerator.App.ViewModels;

public sealed class MainViewModel : ObservableObject
{
    private readonly IAssetImportService assetImportService;
    private readonly IManualAssetEntryService manualAssetEntryService;
    private readonly IAccountGenerationService accountGenerationService;
    private readonly ITemplateRepository templateRepository;
    private readonly IUserCatalogRepository userCatalogRepository;
    private readonly IApplicationCatalogService applicationCatalogService;
    private readonly IFileDialogService fileDialogService;
    private readonly IPreviewWindowService previewWindowService;

    private ApplicationCatalog applicationCatalog = new();
    private UserCatalogOverrides userCatalogOverrides = new();
    private List<AssetInput> loadedAssets = [];
    private string selectedFilePath = string.Empty;
    private string manualInput = string.Empty;
    private string accountDescription = string.Empty;
    private string importPreviewText = string.Empty;
    private string selectedColumnName = "Column 1";
    private string statusMessage = "Loading...";
    private string overridePlatformId = string.Empty;
    private string globalSafeOverride = string.Empty;
    private string accountsPerGroupOverride = string.Empty;
    private string commonOverridesText = string.Empty;
    private string customSafeInput = string.Empty;
    private string customPlatformInput = string.Empty;
    private string? selectedCustomSafe;
    private string? selectedCustomPlatform;
    private bool isFileMode = true;
    private bool removeDuplicates = true;
    private AccountTemplateItemViewModel? selectedTemplate;

    public MainViewModel(
        IAssetImportService assetImportService,
        IManualAssetEntryService manualAssetEntryService,
        IAccountGenerationService accountGenerationService,
        ITemplateRepository templateRepository,
        IUserCatalogRepository userCatalogRepository,
        IApplicationCatalogService applicationCatalogService,
        IFileDialogService fileDialogService,
        IPreviewWindowService previewWindowService)
    {
        this.assetImportService = assetImportService;
        this.manualAssetEntryService = manualAssetEntryService;
        this.accountGenerationService = accountGenerationService;
        this.templateRepository = templateRepository;
        this.userCatalogRepository = userCatalogRepository;
        this.applicationCatalogService = applicationCatalogService;
        this.fileDialogService = fileDialogService;
        this.previewWindowService = previewWindowService;

        BrowseFileCommand = new RelayCommand(BrowseFile);
        PreviewFileCommand = new AsyncRelayCommand(PreviewFileAsync, () => IsFileMode && !string.IsNullOrWhiteSpace(SelectedFilePath));
        LoadAssetsCommand = new AsyncRelayCommand(LoadAssetsAsync, CanLoadAssets);
        ResetInputCommand = new RelayCommand(ResetInput);
        OpenPreviewCommand = new RelayCommand(OpenPreviewWindow, () => loadedAssets.Count > 0 && SelectedTemplate is not null && !string.IsNullOrWhiteSpace(AccountDescription));
        SaveTemplatesCommand = new AsyncRelayCommand(SaveTemplatesAsync, () => Templates.Count > 0);
        ReloadTemplatesCommand = new AsyncRelayCommand(InitializeAsync);
        NewTemplateCommand = new RelayCommand(CreateTemplate);
        DeleteTemplateCommand = new RelayCommand(DeleteSelectedTemplate, () => SelectedTemplate is not null);
        AddGroupCommand = new RelayCommand(AddGroupToSelectedTemplate, () => SelectedTemplate is not null);
        SelectAllOptionalFieldsCommand = new RelayCommand(() => SetOptionalFieldsSelection(true));
        ClearOptionalFieldsCommand = new RelayCommand(() => SetOptionalFieldsSelection(false));
        AddCustomSafeCommand = new AsyncRelayCommand(AddCustomSafeAsync, () => !string.IsNullOrWhiteSpace(CustomSafeInput));
        RemoveCustomSafeCommand = new AsyncRelayCommand(RemoveCustomSafeAsync, () => !string.IsNullOrWhiteSpace(SelectedCustomSafe));
        AddCustomPlatformCommand = new AsyncRelayCommand(AddCustomPlatformAsync, () => !string.IsNullOrWhiteSpace(CustomPlatformInput));
        RemoveCustomPlatformCommand = new AsyncRelayCommand(RemoveCustomPlatformAsync, () => !string.IsNullOrWhiteSpace(SelectedCustomPlatform));
        _ = InitializeAsync();
    }

    public ObservableCollection<AccountTemplateItemViewModel> Templates { get; } = [];
    public ObservableCollection<string> AvailableColumns { get; } = [];
    public ObservableCollection<string> SafeSuggestions { get; } = [];
    public ObservableCollection<string> PlatformSuggestions { get; } = [];
    public ObservableCollection<string> CustomSafes { get; } = [];
    public ObservableCollection<string> CustomPlatforms { get; } = [];
    public ObservableCollection<ExportFieldOptionViewModel> ExportFields { get; } = [];
    public RelayCommand BrowseFileCommand { get; }
    public AsyncRelayCommand PreviewFileCommand { get; }
    public AsyncRelayCommand LoadAssetsCommand { get; }
    public RelayCommand ResetInputCommand { get; }
    public RelayCommand OpenPreviewCommand { get; }
    public AsyncRelayCommand SaveTemplatesCommand { get; }
    public AsyncRelayCommand ReloadTemplatesCommand { get; }
    public RelayCommand NewTemplateCommand { get; }
    public RelayCommand DeleteTemplateCommand { get; }
    public RelayCommand AddGroupCommand { get; }
    public RelayCommand SelectAllOptionalFieldsCommand { get; }
    public RelayCommand ClearOptionalFieldsCommand { get; }
    public AsyncRelayCommand AddCustomSafeCommand { get; }
    public AsyncRelayCommand RemoveCustomSafeCommand { get; }
    public AsyncRelayCommand AddCustomPlatformCommand { get; }
    public AsyncRelayCommand RemoveCustomPlatformCommand { get; }

    public string SelectedFilePath
    {
        get => selectedFilePath;
        set
        {
            if (SetProperty(ref selectedFilePath, value))
            {
                RefreshCommands();
            }
        }
    }

    public string ManualInput
    {
        get => manualInput;
        set
        {
            if (SetProperty(ref manualInput, value))
            {
                RefreshCommands();
            }
        }
    }

    public string AccountDescription
    {
        get => accountDescription;
        set
        {
            if (SetProperty(ref accountDescription, value))
            {
                RefreshCommands();
            }
        }
    }

    public string ImportPreviewText
    {
        get => importPreviewText;
        set => SetProperty(ref importPreviewText, value);
    }

    public string SelectedColumnName
    {
        get => selectedColumnName;
        set => SetProperty(ref selectedColumnName, value);
    }

    public string StatusMessage
    {
        get => statusMessage;
        set => SetProperty(ref statusMessage, value);
    }

    public string OverridePlatformId
    {
        get => overridePlatformId;
        set => SetProperty(ref overridePlatformId, value);
    }

    public string GlobalSafeOverride
    {
        get => globalSafeOverride;
        set => SetProperty(ref globalSafeOverride, value);
    }

    public string AccountsPerGroupOverride
    {
        get => accountsPerGroupOverride;
        set => SetProperty(ref accountsPerGroupOverride, value);
    }

    public string CommonOverridesText
    {
        get => commonOverridesText;
        set => SetProperty(ref commonOverridesText, value);
    }

    public string CustomSafeInput
    {
        get => customSafeInput;
        set
        {
            if (SetProperty(ref customSafeInput, value))
            {
                AddCustomSafeCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string CustomPlatformInput
    {
        get => customPlatformInput;
        set
        {
            if (SetProperty(ref customPlatformInput, value))
            {
                AddCustomPlatformCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string? SelectedCustomSafe
    {
        get => selectedCustomSafe;
        set
        {
            if (SetProperty(ref selectedCustomSafe, value))
            {
                RemoveCustomSafeCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string? SelectedCustomPlatform
    {
        get => selectedCustomPlatform;
        set
        {
            if (SetProperty(ref selectedCustomPlatform, value))
            {
                RemoveCustomPlatformCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public bool IsFileMode
    {
        get => isFileMode;
        set
        {
            if (SetProperty(ref isFileMode, value))
            {
                RaisePropertyChanged(nameof(IsManualMode));
                RaisePropertyChanged(nameof(FileModeVisibility));
                RaisePropertyChanged(nameof(ManualModeVisibility));
                RaisePropertyChanged(nameof(InputModeSummary));
                RefreshCommands();
            }
        }
    }

    public bool IsManualMode
    {
        get => !IsFileMode;
        set
        {
            if (value)
            {
                IsFileMode = false;
            }
        }
    }

    public bool RemoveDuplicates
    {
        get => removeDuplicates;
        set => SetProperty(ref removeDuplicates, value);
    }

    public Visibility FileModeVisibility => IsFileMode ? Visibility.Visible : Visibility.Collapsed;
    public Visibility ManualModeVisibility => IsFileMode ? Visibility.Collapsed : Visibility.Visible;

    public string InputModeSummary => IsFileMode
        ? "Modo guiado por archivo: importa un CSV/TXT, informa el ticket ITSM y selecciona la columna con servidores."
        : "Modo manual: informa el ticket ITSM y pega una lista simple, una maquina por linea.";

    public string AssetSummary => loadedAssets.Count == 0 ? "Todavía no hay activos cargados." : $"{loadedAssets.Count} activos listos para generar cuentas.";
    public string TemplateSummary => SelectedTemplate?.TemplateSummary ?? "Selecciona o crea una plantilla.";
    public string ExportFieldSummary
    {
        get
        {
            var required = ExportFields.Count(option => option.Required);
            var optional = ExportFields.Count(option => !option.Required && option.IsSelected);
            return $"{required} campos obligatorios + {optional} opcionales seleccionados.";
        }
    }

    public AccountTemplateItemViewModel? SelectedTemplate
    {
        get => selectedTemplate;
        set
        {
            if (SetProperty(ref selectedTemplate, value) && value is not null)
            {
                OverridePlatformId = value.PlatformId;
                RaisePropertyChanged(nameof(TemplateSummary));
                RefreshCommands();
            }
        }
    }

    public async Task InitializeAsync()
    {
        try
        {
            applicationCatalog = await applicationCatalogService.GetAsync().ConfigureAwait(true);
            userCatalogOverrides = await userCatalogRepository.GetAsync().ConfigureAwait(true);
            var templates = await templateRepository.GetTemplatesAsync().ConfigureAwait(true);

            Templates.Clear();
            foreach (var template in templates.Select(AccountTemplateItemViewModel.FromModel))
            {
                PrepareTemplate(template);
                Templates.Add(template);
            }

            RebuildCatalogCollections();

            ExportFields.Clear();
            foreach (var option in applicationCatalog.ExportProfile.Columns.Select(ExportFieldOptionViewModel.FromDefinition))
            {
                option.PropertyChanged += (_, _) => RaisePropertyChanged(nameof(ExportFieldSummary));
                ExportFields.Add(option);
            }

            SelectedTemplate = Templates.FirstOrDefault();
            StatusMessage = "Catálogo y plantillas cargados.";
        }
        catch (Exception exception)
        {
            StatusMessage = $"Initialization error: {exception.Message}";
        }

        RaisePropertyChanged(nameof(AssetSummary));
        RaisePropertyChanged(nameof(TemplateSummary));
        RaisePropertyChanged(nameof(ExportFieldSummary));
        RefreshCommands();
    }

    private void RebuildCatalogCollections()
    {
        SafeSuggestions.Clear();
        foreach (var safe in applicationCatalog.SafeSuggestions.Concat(userCatalogOverrides.CustomSafeSuggestions).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            SafeSuggestions.Add(safe);
        }

        PlatformSuggestions.Clear();
        foreach (var platform in applicationCatalog.PlatformSuggestions.Concat(userCatalogOverrides.CustomPlatformSuggestions).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            PlatformSuggestions.Add(platform);
        }

        CustomSafes.Clear();
        foreach (var safe in userCatalogOverrides.CustomSafeSuggestions.OrderBy(value => value))
        {
            CustomSafes.Add(safe);
        }

        CustomPlatforms.Clear();
        foreach (var platform in userCatalogOverrides.CustomPlatformSuggestions.OrderBy(value => value))
        {
            CustomPlatforms.Add(platform);
        }
    }

    private void BrowseFile()
    {
        var path = fileDialogService.OpenFile("CSV or TXT (*.csv;*.txt)|*.csv;*.txt|All files (*.*)|*.*");
        if (!string.IsNullOrWhiteSpace(path))
        {
            SelectedFilePath = path;
        }
    }

    private async Task PreviewFileAsync()
    {
        try
        {
            var preview = await assetImportService.PreviewAsync(SelectedFilePath).ConfigureAwait(true);
            AvailableColumns.Clear();
            foreach (var column in preview.Columns)
            {
                AvailableColumns.Add(column);
            }

            SelectedColumnName = AvailableColumns.FirstOrDefault() ?? "Column 1";
            ImportPreviewText = string.Join(Environment.NewLine, preview.PreviewRows.Select(row => string.Join(" | ", row)));
            StatusMessage = "Vista previa del archivo preparada.";
        }
        catch (Exception exception)
        {
            StatusMessage = $"Preview failed: {exception.Message}";
        }
    }

    private async Task LoadAssetsAsync()
    {
        try
        {
            if (IsFileMode)
            {
                if (AvailableColumns.Count == 0)
                {
                    await PreviewFileAsync().ConfigureAwait(true);
                }

                var index = Math.Max(AvailableColumns.IndexOf(SelectedColumnName), 0);
                var imported = await assetImportService.ImportAsync(SelectedFilePath, index).ConfigureAwait(true);
                loadedAssets = imported.Assets.ToList();
                ImportPreviewText = string.Join(Environment.NewLine, imported.PreviewRows.Select(row => string.Join(" | ", row)));
            }
            else
            {
                loadedAssets = manualAssetEntryService.Parse(ManualInput, RemoveDuplicates).ToList();
                ImportPreviewText = string.Join(Environment.NewLine, loadedAssets.Select(asset => asset.Value));
            }

            StatusMessage = $"{loadedAssets.Count} activos cargados para el ticket {AccountDescription.Trim()}.";
        }
        catch (Exception exception)
        {
            StatusMessage = $"Load failed: {exception.Message}";
        }

        RaisePropertyChanged(nameof(AssetSummary));
        RefreshCommands();
    }

    private void ResetInput()
    {
        SelectedFilePath = string.Empty;
        ManualInput = string.Empty;
        AccountDescription = string.Empty;
        ImportPreviewText = string.Empty;
        AvailableColumns.Clear();
        SelectedColumnName = "Column 1";
        loadedAssets = [];
        StatusMessage = "Entrada reiniciada.";
        RaisePropertyChanged(nameof(AssetSummary));
        RefreshCommands();
    }

    private void OpenPreviewWindow()
    {
        if (SelectedTemplate is null)
        {
            return;
        }

        try
        {
            var commonFieldOverrides = DictionaryParser.ParseMultiline(CommonOverridesText);
            commonFieldOverrides["accountDescription"] = AccountDescription.Trim();

            var request = new GenerationRequest
            {
                Assets = loadedAssets,
                Template = SelectedTemplate.ToModel(),
                Overrides = new GenerationProfileOverride
                {
                    PlatformId = string.IsNullOrWhiteSpace(OverridePlatformId) ? null : OverridePlatformId.Trim(),
                    GlobalSafeName = string.IsNullOrWhiteSpace(GlobalSafeOverride) ? null : GlobalSafeOverride.Trim(),
                    AccountsPerGroupOverride = int.TryParse(AccountsPerGroupOverride, out var count) ? count : null,
                    CommonFieldOverrides = commonFieldOverrides
                }
            };

            var rows = accountGenerationService.Generate(request);
            var profile = BuildActiveExportProfile();
            previewWindowService.ShowPreview(rows, profile, AccountDescription.Trim());
            StatusMessage = $"Preview abierto con {rows.Count} filas.";
        }
        catch (Exception exception)
        {
            StatusMessage = $"Preview failed: {exception.Message}";
        }
    }

    private async Task SaveTemplatesAsync()
    {
        try
        {
            var templates = Templates.Select(template => template.ToModel()).ToList();
            var errors = templates.SelectMany(template => AccountTemplateValidator.Validate(template).Errors).ToList();
            if (errors.Count > 0)
            {
                StatusMessage = string.Join(" ", errors.Take(3));
                return;
            }

            await templateRepository.SaveTemplatesAsync(templates).ConfigureAwait(true);
            StatusMessage = "Plantillas guardadas de forma segura.";
        }
        catch (Exception exception)
        {
            StatusMessage = $"Save failed: {exception.Message}";
        }
    }

    private async Task AddCustomSafeAsync()
    {
        var value = CustomSafeInput.Trim();
        if (string.IsNullOrWhiteSpace(value))
        {
            return;
        }

        if (!userCatalogOverrides.CustomSafeSuggestions.Contains(value, StringComparer.OrdinalIgnoreCase))
        {
            userCatalogOverrides.CustomSafeSuggestions.Add(value);
            await PersistUserCatalogAsync("Safe personalizado guardado.").ConfigureAwait(true);
        }

        CustomSafeInput = string.Empty;
    }

    private async Task RemoveCustomSafeAsync()
    {
        if (string.IsNullOrWhiteSpace(SelectedCustomSafe))
        {
            return;
        }

        userCatalogOverrides.CustomSafeSuggestions.RemoveAll(value => string.Equals(value, SelectedCustomSafe, StringComparison.OrdinalIgnoreCase));
        SelectedCustomSafe = null;
        await PersistUserCatalogAsync("Safe personalizado eliminado.").ConfigureAwait(true);
    }

    private async Task AddCustomPlatformAsync()
    {
        var value = CustomPlatformInput.Trim();
        if (string.IsNullOrWhiteSpace(value))
        {
            return;
        }

        if (!userCatalogOverrides.CustomPlatformSuggestions.Contains(value, StringComparer.OrdinalIgnoreCase))
        {
            userCatalogOverrides.CustomPlatformSuggestions.Add(value);
            await PersistUserCatalogAsync("Plataforma personalizada guardada.").ConfigureAwait(true);
        }

        CustomPlatformInput = string.Empty;
    }

    private async Task RemoveCustomPlatformAsync()
    {
        if (string.IsNullOrWhiteSpace(SelectedCustomPlatform))
        {
            return;
        }

        userCatalogOverrides.CustomPlatformSuggestions.RemoveAll(value => string.Equals(value, SelectedCustomPlatform, StringComparison.OrdinalIgnoreCase));
        SelectedCustomPlatform = null;
        await PersistUserCatalogAsync("Plataforma personalizada eliminada.").ConfigureAwait(true);
    }

    private async Task PersistUserCatalogAsync(string successMessage)
    {
        await userCatalogRepository.SaveAsync(userCatalogOverrides).ConfigureAwait(true);
        RebuildCatalogCollections();
        StatusMessage = successMessage;
    }

    private void CreateTemplate()
    {
        var template = new AccountTemplateItemViewModel
        {
            Name = "New Template",
            PlatformId = PlatformSuggestions.FirstOrDefault() ?? "WinServerLocal",
            Description = "Plantilla editable para onboarding"
        };

        PrepareTemplate(template);
        template.Groups.Add(CreateDefaultGroup("grupo", SafeSuggestions.FirstOrDefault() ?? "SAFE_NAME", "user_{asset}_{index}", "cuenta-{index}", "deviceType=Windows"));
        Templates.Add(template);
        SelectedTemplate = template;
        StatusMessage = "Nueva plantilla creada.";
        RaisePropertyChanged(nameof(TemplateSummary));
        RefreshCommands();
    }

    private void AddGroupToSelectedTemplate()
    {
        if (SelectedTemplate is null)
        {
            return;
        }

        SelectedTemplate.Groups.Add(CreateDefaultGroup("grupo", SafeSuggestions.FirstOrDefault() ?? "SAFE_NAME", "user_{asset}_{index}", "cuenta-{index}", string.Empty));
        RaisePropertyChanged(nameof(TemplateSummary));
    }

    private void DeleteSelectedTemplate()
    {
        if (SelectedTemplate is null)
        {
            return;
        }

        var templateToRemove = SelectedTemplate;
        Templates.Remove(templateToRemove);
        SelectedTemplate = Templates.FirstOrDefault();
        StatusMessage = "Plantilla eliminada.";
        RaisePropertyChanged(nameof(TemplateSummary));
        RefreshCommands();
    }

    private void RemoveGroup(AccountGroupTemplateItemViewModel group)
    {
        if (SelectedTemplate is null)
        {
            return;
        }

        SelectedTemplate.Groups.Remove(group);
        RaisePropertyChanged(nameof(TemplateSummary));
    }

    private void SetOptionalFieldsSelection(bool isSelected)
    {
        foreach (var option in ExportFields.Where(option => !option.Required))
        {
            option.IsSelected = isSelected;
        }

        RaisePropertyChanged(nameof(ExportFieldSummary));
    }

    private CyberArkExportProfile BuildActiveExportProfile()
    {
        return new CyberArkExportProfile
        {
            DefaultValues = new Dictionary<string, string>(applicationCatalog.ExportProfile.DefaultValues, StringComparer.OrdinalIgnoreCase),
            Columns = ExportFields
                .Where(option => option.Required || option.IsSelected)
                .Select(option => option.ToDefinition())
                .ToList()
        };
    }

    private AccountGroupTemplateItemViewModel CreateDefaultGroup(string name, string safe, string userPattern, string accountNamePattern, string defaultFields)
    {
        var group = new AccountGroupTemplateItemViewModel
        {
            Name = name,
            SafeName = safe,
            UserNamePattern = userPattern,
            AccountNamePattern = accountNamePattern,
            AccountsPerAsset = 1,
            DefaultFieldsInline = defaultFields
        };

        group.AttachActions(RemoveGroup);
        group.PropertyChanged += (_, _) => RaisePropertyChanged(nameof(TemplateSummary));
        return group;
    }

    private void PrepareTemplate(AccountTemplateItemViewModel template)
    {
        foreach (var group in template.Groups)
        {
            group.AttachActions(RemoveGroup);
            group.PropertyChanged += (_, _) => RaisePropertyChanged(nameof(TemplateSummary));
        }
    }

    private bool CanLoadAssets()
    {
        if (string.IsNullOrWhiteSpace(AccountDescription))
        {
            return false;
        }

        return IsFileMode
            ? !string.IsNullOrWhiteSpace(SelectedFilePath)
            : !string.IsNullOrWhiteSpace(ManualInput);
    }

    private void RefreshCommands()
    {
        PreviewFileCommand.RaiseCanExecuteChanged();
        LoadAssetsCommand.RaiseCanExecuteChanged();
        OpenPreviewCommand.RaiseCanExecuteChanged();
        SaveTemplatesCommand.RaiseCanExecuteChanged();
        ReloadTemplatesCommand.RaiseCanExecuteChanged();
        DeleteTemplateCommand.RaiseCanExecuteChanged();
        AddGroupCommand.RaiseCanExecuteChanged();
        AddCustomSafeCommand.RaiseCanExecuteChanged();
        RemoveCustomSafeCommand.RaiseCanExecuteChanged();
        AddCustomPlatformCommand.RaiseCanExecuteChanged();
        RemoveCustomPlatformCommand.RaiseCanExecuteChanged();
    }
}
