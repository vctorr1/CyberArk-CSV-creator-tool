using CyberArkCsvGenerator.Application.Services;
using CyberArkCsvGenerator.Domain.Models;

namespace CyberArkCsvGenerator.Tests;

public sealed class ManualAssetEntryServiceTests
{
    private readonly ManualAssetEntryService service = new();

    [Fact]
    public void Parse_RemovesBlankLinesAndDuplicates_ByDefault()
    {
        const string rawInput = """
            srv-01

              srv-02
            SRV-01
            
            10.0.0.5
            """;

        var assets = service.Parse(rawInput);

        Assert.Collection(
            assets,
            asset =>
            {
                Assert.Equal("srv-01", asset.Value);
                Assert.Equal(AssetInputSource.Manual, asset.Source);
                Assert.Equal(1, asset.SourceLine);
            },
            asset =>
            {
                Assert.Equal("srv-02", asset.Value);
                Assert.Equal(3, asset.SourceLine);
            },
            asset =>
            {
                Assert.Equal("10.0.0.5", asset.Value);
                Assert.Equal(6, asset.SourceLine);
            });
    }

    [Fact]
    public void Parse_PreservesDuplicates_WhenConfigured()
    {
        const string rawInput = """
            srv-01
            SRV-01
            srv-02
            """;

        var assets = service.Parse(rawInput, removeDuplicates: false);

        Assert.Equal(3, assets.Count);
        Assert.Equal(
            new[] { "srv-01", "SRV-01", "srv-02" }.AsEnumerable(),
            assets.Select(asset => asset.Value));
    }
}
