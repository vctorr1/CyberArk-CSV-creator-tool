using CyberArkCsvGenerator.Domain.Models;

namespace CyberArkCsvGenerator.App.ViewModels;

public sealed class ExportFieldOptionViewModel : ObservableObject
{
    private bool isSelected;

    public required string Header { get; init; }
    public required string SourceKey { get; init; }
    public string Description { get; init; } = string.Empty;
    public string DefaultValue { get; init; } = string.Empty;
    public bool Required { get; init; }

    public bool IsSelected
    {
        get => Required || isSelected;
        set
        {
            if (Required)
            {
                return;
            }

            SetProperty(ref isSelected, value);
        }
    }

    public bool CanEditSelection => !Required;
    public string PillText => Required ? "Obligatorio" : "Opcional";

    public ExportColumnDefinition ToDefinition()
    {
        return new ExportColumnDefinition
        {
            Header = Header,
            SourceKey = SourceKey,
            Description = Description,
            DefaultValue = DefaultValue,
            Required = Required,
            SelectedByDefault = IsSelected
        };
    }

    public static ExportFieldOptionViewModel FromDefinition(ExportColumnDefinition definition)
    {
        return new ExportFieldOptionViewModel
        {
            Header = definition.Header,
            SourceKey = definition.SourceKey,
            Description = definition.Description,
            DefaultValue = definition.DefaultValue,
            Required = definition.Required,
            IsSelected = definition.Required || definition.SelectedByDefault
        };
    }
}
