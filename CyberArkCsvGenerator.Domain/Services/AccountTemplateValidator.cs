using CyberArkCsvGenerator.Domain.Models;

namespace CyberArkCsvGenerator.Domain.Services;

public static class AccountTemplateValidator
{
    public static ValidationResult Validate(AccountTemplate template)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(template.Name))
        {
            errors.Add("Template name is required.");
        }

        if (string.IsNullOrWhiteSpace(template.PlatformId))
        {
            errors.Add("Platform is required.");
        }

        if (template.Groups.Count == 0)
        {
            errors.Add("At least one account group is required.");
        }

        foreach (var group in template.Groups)
        {
            if (string.IsNullOrWhiteSpace(group.Name))
            {
                errors.Add("Each account group must have a name.");
            }

            if (string.IsNullOrWhiteSpace(group.SafeName))
            {
                errors.Add($"Group '{group.Name}' must define a safe.");
            }

            if (group.AccountsPerAsset <= 0)
            {
                errors.Add($"Group '{group.Name}' must generate at least one account per asset.");
            }
        }

        return errors.Count == 0 ? ValidationResult.Success() : ValidationResult.Failure(errors);
    }

    public static ValidationResult ValidateGeneratedRows(IEnumerable<GeneratedAccountRow> rows, CyberArkExportProfile exportProfile)
    {
        var errors = new List<string>();
        var index = 1;

        foreach (var row in rows)
        {
            if (string.IsNullOrWhiteSpace(row.AssetAddress))
            {
                errors.Add($"Row {index}: Address is required.");
            }

            if (string.IsNullOrWhiteSpace(row.PlatformId))
            {
                errors.Add($"Row {index}: Platform is required.");
            }

            if (string.IsNullOrWhiteSpace(row.SafeName))
            {
                errors.Add($"Row {index}: Safe is required.");
            }

            foreach (var column in exportProfile.Columns.Where(column => column.Required))
            {
                var value = ResolveField(row, column.SourceKey, column.DefaultValue);
                if (string.IsNullOrWhiteSpace(value))
                {
                    errors.Add($"Row {index}: Column '{column.Header}' is required.");
                }
            }

            index++;
        }

        return errors.Count == 0 ? ValidationResult.Success() : ValidationResult.Failure(errors);
    }

    private static string ResolveField(GeneratedAccountRow row, string key, string defaultValue)
    {
        return key.ToLowerInvariant() switch
        {
            "address" => row.AssetAddress,
            "platformid" => row.PlatformId,
            "safename" => row.SafeName,
            "username" => row.UserName,
            "groupname" => row.GroupName,
            _ => row.Fields.TryGetValue(key, out var value) ? value : defaultValue
        };
    }
}
