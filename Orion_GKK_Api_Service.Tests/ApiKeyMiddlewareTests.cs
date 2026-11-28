using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Orion_GKK_Api_Service.Middleware;
using Xunit;

namespace Orion_GKK_Api_Service.Tests;

public class ApiKeyMiddlewareTests
{
    private const string GecerliAnahtar = "O8gwpxythqObNqU2kN+aJRVeKjBNozUCz6vKTZ5EXt4=";

    private static IConfiguration BuildConfig(string? apiKey)
    {
        var dict = new Dictionary<string, string?>();
        if (apiKey != null)
            dict["ApiKey"] = apiKey;
        return new ConfigurationBuilder().AddInMemoryCollection(dict).Build();
    }

    /// <summary>
    /// Middleware'i çalıştırır; sonraki delege çağrıldı mı ve son status kodu nedir döner.
    /// </summary>
    private static async Task<(int Status, bool NextCalled)> Invoke(
        string path, string method, string? providedKey, string? configuredKey)
    {
        var nextCalled = false;
        RequestDelegate next = ctx =>
        {
            nextCalled = true;
            ctx.Response.StatusCode = StatusCodes.Status200OK;
            return Task.CompletedTask;
        };

        var middleware = new ApiKeyMiddleware(next, BuildConfig(configuredKey));

        var context = new DefaultHttpContext();
        context.Request.Path = path;
        context.Request.Method = method;
        context.Response.Body = new MemoryStream();
        if (providedKey != null)
            context.Request.Headers[ApiKeyMiddleware.HeaderName] = providedKey;

        await middleware.InvokeAsync(context);
        return (context.Response.StatusCode, nextCalled);
    }

    [Fact]
    public async Task ApiYolu_AnahtarYok_Doner401()
    {
        var (status, nextCalled) = await Invoke("/api/SsdMusteri", "GET", providedKey: null, configuredKey: GecerliAnahtar);
        Assert.Equal(StatusCodes.Status401Unauthorized, status);
        Assert.False(nextCalled);
    }

    [Fact]
    public async Task ApiYolu_DogruAnahtar_SonrakiCagrilir()
    {
        var (status, nextCalled) = await Invoke("/api/SsdMusteri", "GET", providedKey: GecerliAnahtar, configuredKey: GecerliAnahtar);
        Assert.Equal(StatusCodes.Status200OK, status);
        Assert.True(nextCalled);
    }

    [Fact]
    public async Task ApiYolu_YanlisAnahtar_Doner401()
    {
        var (status, nextCalled) = await Invoke("/api/SsdMusteri", "GET", providedKey: "yanlis-anahtar", configuredKey: GecerliAnahtar);
        Assert.Equal(StatusCodes.Status401Unauthorized, status);
        Assert.False(nextCalled);
    }

    [Fact]
    public async Task ApiDisiYol_AnahtarsizGecer()
    {
        // /swagger gibi api dışı yollar korunmaz
        var (_, nextCalled) = await Invoke("/swagger/index.html", "GET", providedKey: null, configuredKey: GecerliAnahtar);
        Assert.True(nextCalled);
    }

    [Fact]
    public async Task OptionsPreflight_AnahtarsizGecer()
    {
        // CORS preflight (OPTIONS) muaf
        var (_, nextCalled) = await Invoke("/api/SsdMusteri", "OPTIONS", providedKey: null, configuredKey: GecerliAnahtar);
        Assert.True(nextCalled);
    }

    [Fact]
    public async Task SunucudaAnahtarYapilandirilmamis_Doner401()
    {
        // Yanlış kurulum: config'de ApiKey yok -> erişim reddedilir
        var (status, nextCalled) = await Invoke("/api/SsdMusteri", "GET", providedKey: "herhangi", configuredKey: null);
        Assert.Equal(StatusCodes.Status401Unauthorized, status);
        Assert.False(nextCalled);
    }
}
