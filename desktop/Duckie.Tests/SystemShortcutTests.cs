using Duckie.Shared;
using Duckie.Shared.Services.UserConfigs;
using System.IO;
using System.Xml.Serialization;
using Xunit;

namespace Duckie.Tests;

public class SystemShortcutTests
{
    [Fact]
    public void MissingAndEmptyFavoritesHaveDifferentMeanings()
    {
        var serializer = new XmlSerializer(typeof(UserConfig));
        var legacy = (UserConfig)serializer.Deserialize(new StringReader("<UserConfig/>"));
        Assert.Equal(new[] { "rundll32.exe", "ncpa.cpl", "eventvwr.msc", "appwiz.cpl", "firewall.cpl", "taskmgr.exe" },
            SystemShortcut.Favorites(legacy).Select(tool => tool.Target));
        legacy.SystemFavorites = [];
        using var writer = new StringWriter();
        serializer.Serialize(writer, legacy);
        var saved = (UserConfig)serializer.Deserialize(new StringReader(writer.ToString()));
        Assert.Empty(SystemShortcut.Favorites(saved));
    }

    [Fact]
    public void OnlyUniqueBuiltInTargetsCanBePinned()
    {
        var config = new UserConfig { SystemFavorites = ["other.exe", "ncpa.cpl", "ncpa.cpl"] };
        Assert.Equal("ncpa.cpl", Assert.Single(SystemShortcut.Favorites(config)).Target);
        Assert.Equal(SystemShortcut.All.Length, SystemShortcut.All.Select(tool => tool.Target).Distinct().Count());
    }

    [Theory]
    [InlineData("网络适配器")]
    [InlineData("network ADAPTERS")]
    [InlineData("NCPA")]
    public void SearchMatchesBothLanguagesAndCommand(string query)
    {
        Assert.Equal("ncpa.cpl", Assert.Single(SystemShortcut.All, tool => tool.Matches(query)).Target);
    }
}
