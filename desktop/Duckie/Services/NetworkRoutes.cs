using Duckie.Shared.Services.UserConfigs;
using Duckie.Shared.Utils.Localization;
using System.Net;
using System.Net.Http;

namespace Duckie.Services;

internal static class NetworkRoutes
{
    internal const string SystemDefault = "system", Direct = "direct", Local = "local";

    internal static NetworkSettings Load() => UserConfigService.Get().Network ?? new NetworkSettings();

    internal static string Address(string host, int port)
    {
        if (port < 1 || port > 65535 || Uri.CheckHostName(host) == UriHostNameType.Unknown)
            throw new ArgumentException(LocKey.Forward_Upstream.Text());
        return new UriBuilder("http", host, port).Uri.GetLeftPart(UriPartial.Authority);
    }

    internal static string LocalAddress(this NetworkSettings settings) => $"http://127.0.0.1:{settings.Port}";

    internal static IEnumerable<NetworkRoute> Choices(this NetworkSettings settings)
    {
        yield return new NetworkRoute { Id = Direct, Name = LocKey.Label_DirectConnection.Text() };
        yield return new NetworkRoute { Id = Local, Name = "Duckie", Address = settings.LocalAddress() };
        foreach (var route in settings.Routes) yield return route;
    }

    internal static NetworkRoute Resolve(this NetworkSettings settings, string id) =>
        settings.Choices().Single(route => route.Id == id);

    internal static HttpClientHandler Handler(NetworkSettings settings)
    {
        var handler = new HttpClientHandler { AllowAutoRedirect = false };
        if (settings.AppRoute == SystemDefault) return handler;
        if (settings.AppRoute == Direct) handler.UseProxy = false;
        else
        {
            if (settings.AppRoute == Local && !LocalProxyService.Instance.IsRunning)
                throw new InvalidOperationException(LocKey.Forward_Stopped.Text());
            handler.Proxy = new WebProxy(settings.Resolve(settings.AppRoute).Address);
        }
        return handler;
    }

    internal static void Start(this NetworkSettings settings)
    {
        if (settings.UpstreamId == Local) throw new ArgumentException(LocKey.RouteInvalid.Text());
        LocalProxyService.Instance.Start(settings.Resolve(settings.UpstreamId).Address, settings.Port,
            settings.WindowsAuth, settings.OverrideAgent ? settings.Agent : null);
    }
}
