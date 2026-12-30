using Duckie.Services;
using Duckie.Shared.Services.UserConfigs;
using System.IO;
using System.Xml.Serialization;
using Xunit;

namespace Duckie.Tests;

public class UpdateProxyTests
{
    [Theory]
    [InlineData("system", "")]
    [InlineData("direct", "")]
    [InlineData("local", "")]
    [InlineData("office", "http://localhost:8123")]
    [InlineData("missing", "")]
    public void MigratesOnlySelectedRoute(string route, string expected)
    {
        var serializer = new XmlSerializer(typeof(UserConfig));
        using var input = new StringReader($"<UserConfig><Network><AppRoute>{route}</AppRoute>" +
            "<Routes><NetworkRoute><Id>office</Id><Address>http://localhost:8123</Address></NetworkRoute></Routes>" +
            "</Network><Language>zh-CN</Language></UserConfig>");
        var config = (UserConfig)serializer.Deserialize(input);
        Assert.Equal(expected, config.UpdateProxy);
        Assert.Equal("zh-CN", config.Language);
        using var output = new StringWriter();
        serializer.Serialize(output, config);
        Assert.DoesNotContain("<Network", output.ToString());
        Assert.Equal(expected, ((UserConfig)serializer.Deserialize(new StringReader(output.ToString()))).UpdateProxy);
        using var handler = UpdateService.CreateHandler(expected);
        Assert.False(handler.AllowAutoRedirect);
        Assert.True(handler.UseProxy);
        if (route == "office") Assert.Equal(expected, ((System.Net.WebProxy)handler.Proxy).Address.GetLeftPart(UriPartial.Authority));
        else Assert.Null(handler.Proxy);
    }

    [Fact]
    public void LegacyDirectSettingUsesSystemDefaults()
    {
        Assert.Equal("", new UserConfig { UpdateProxy = "direct" }.UpdateProxy);
    }

    [Theory]
    [InlineData("direct")]
    [InlineData("http://u:p@server")]
    [InlineData("http://server:0")]
    [InlineData("http://server/path")]
    [InlineData("file:///test")]
    [InlineData("localhost:1234")]
    public void RejectsInvalidProxy(string address) => Assert.False(UserConfig.IsValidUpdateProxy(address));
}
