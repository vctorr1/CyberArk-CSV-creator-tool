using CyberArkCsvGenerator.Application.Abstractions;
using CyberArkCsvGenerator.Domain.Models;
using CyberArkCsvGenerator.Domain.Services;

namespace CyberArkCsvGenerator.Application.Services;

public sealed class AccountGenerationService : IAccountGenerationService
{
    public IReadOnlyList<GeneratedAccountRow> Generate(GenerationRequest request)
    {
        var validation = AccountTemplateValidator.Validate(request.Template);
        if (!validation.IsValid)
        {
            throw new InvalidOperationException(string.Join(Environment.NewLine, validation.Errors));
        }

        var rows = new List<GeneratedAccountRow>();

        foreach (var asset in request.Assets)
        {
            foreach (var group in request.Template.Groups)
            {
                request.Overrides.GroupOverrides.TryGetValue(group.Id, out var groupOverride);
                var count = groupOverride?.AccountsPerAsset
                    ?? request.Overrides.AccountsPerGroupOverride
                    ?? group.AccountsPerAsset;

                var safeName = groupOverride?.SafeName
                    ?? request.Overrides.GlobalSafeName
                    ?? group.SafeName;

                for (var sequence = 1; sequence <= count; sequence++)
                {
                    rows.Add(CreateRow(asset, request.Template, request.Overrides, group, groupOverride, safeName, sequence));
                }
            }
        }

        return rows;
    }

    private static GeneratedAccountRow CreateRow(
        AssetInput asset,
        AccountTemplate template,
        GenerationProfileOverride overrides,
        AccountGroupTemplate group,
        GroupOverride? groupOverride,
        string safeName,
        int sequence)
    {
        var platformId = overrides.PlatformId ?? template.PlatformId;
        var fields = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (var field in template.CommonFields)
        {
            fields[field.Key] = ResolvePattern(field.Value, asset.Value, group.Name, sequence, platformId);
        }

        foreach (var field in group.DefaultFields)
        {
            fields[field.Key] = ResolvePattern(field.Value, asset.Value, group.Name, sequence, platformId);
        }

        foreach (var field in overrides.CommonFieldOverrides)
        {
            fields[field.Key] = ResolvePattern(field.Value, asset.Value, group.Name, sequence, platformId);
        }

        if (groupOverride is not null)
        {
            foreach (var field in groupOverride.FieldOverrides)
            {
                fields[field.Key] = ResolvePattern(field.Value, asset.Value, group.Name, sequence, platformId);
            }
        }

        if (!fields.ContainsKey("accountName"))
        {
            var accountNamePattern = string.IsNullOrWhiteSpace(group.AccountNamePattern)
                ? "cuenta-{index}"
                : group.AccountNamePattern;

            fields["accountName"] = ResolvePattern(accountNamePattern, asset.Value, group.Name, sequence, platformId);
        }

        var userNamePattern = string.IsNullOrWhiteSpace(group.UserNamePattern)
            ? "{group}_{asset}_{index}"
            : group.UserNamePattern;

        return new GeneratedAccountRow
        {
            AssetAddress = asset.Value,
            PlatformId = platformId,
            SafeName = safeName,
            GroupName = group.Name,
            Sequence = sequence,
            UserName = ResolvePattern(userNamePattern, asset.Value, group.Name, sequence, platformId),
            Fields = fields
        };
    }

    private static string ResolvePattern(string pattern, string asset, string group, int sequence, string platformId)
    {
        return pattern
            .Replace("{asset}", asset, StringComparison.OrdinalIgnoreCase)
            .Replace("{group}", group, StringComparison.OrdinalIgnoreCase)
            .Replace("{index}", sequence.ToString(), StringComparison.OrdinalIgnoreCase)
            .Replace("{platform}", platformId, StringComparison.OrdinalIgnoreCase);
    }
}
