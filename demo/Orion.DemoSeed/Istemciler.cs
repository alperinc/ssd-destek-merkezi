using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Orion.DemoSeed;

/// <summary>Arayüzde gerçek bir kullanıcı oturumu: çerez + antiforgery token ile form gönderir.</summary>
public sealed class UiOturum : IDisposable
{
    private readonly HttpClient _http;
    public string Ad { get; }

    public UiOturum(string temelUrl, string ad)
    {
        Ad = ad;
        var handler = new HttpClientHandler { CookieContainer = new CookieContainer(), AllowAutoRedirect = false, UseCookies = true };
        _http = new HttpClient(handler) { BaseAddress = new Uri(temelUrl), Timeout = TimeSpan.FromSeconds(60) };
    }

    private static readonly Regex TokenRx = new(@"name=""__RequestVerificationToken""[^>]*value=""([^""]+)""", RegexOptions.Compiled);
    private static readonly Regex HataRx = new(@"class=""(?:alert alert-danger|uyari hata)[^""]*""[^>]*>(.*?)</div>", RegexOptions.Singleline | RegexOptions.Compiled);

    public async Task<string> SayfaAl(string yol)
    {
        var r = await _http.GetAsync(yol);
        var govde = await r.Content.ReadAsStringAsync();
        if ((int)r.StatusCode >= 400) throw new Exception($"[{Ad}] GET {yol} -> {(int)r.StatusCode}");
        return govde;
    }

    /// <summary>Formu açar, token'ı alır ve gönderir. Başarı: yönlendirme (302). Form yeniden çizilirse hata fırlatır.</summary>
    public async Task<string> FormGonder(string formSayfasi, string hedef, IEnumerable<KeyValuePair<string, string?>> alanlar)
    {
        var sayfa = await SayfaAl(formSayfasi);
        var m = TokenRx.Match(sayfa);
        if (!m.Success) throw new Exception($"[{Ad}] {formSayfasi} sayfasında antiforgery token bulunamadı.");
        var liste = alanlar.Where(a => a.Value != null).Select(a => new KeyValuePair<string, string>(a.Key, a.Value!)).ToList();
        liste.Add(new("__RequestVerificationToken", WebUtility.HtmlDecode(m.Groups[1].Value)));
        var r = await _http.PostAsync(hedef, new FormUrlEncodedContent(liste));
        if (r.StatusCode is HttpStatusCode.Redirect or HttpStatusCode.Found or HttpStatusCode.SeeOther)
            return r.Headers.Location?.ToString() ?? "";
        var govde = await r.Content.ReadAsStringAsync();
        var hata = HataRx.Match(govde);
        var mesaj = hata.Success ? Regex.Replace(hata.Groups[1].Value, "<.*?>", " ").Trim() : $"HTTP {(int)r.StatusCode}";
        throw new Exception($"[{Ad}] POST {hedef} başarısız: {WebUtility.HtmlDecode(mesaj)}");
    }

    public async Task OperatorGiris(string email, string sifre)
    {
        var konum = await FormGonder("/Admin/Login?cikis=true", "/Admin/Login", new Dictionary<string, string?> { ["email"] = email, ["password"] = sifre, ["rememberMe"] = "false" });
        if (konum.Contains("/Admin/Login", StringComparison.OrdinalIgnoreCase)) throw new Exception($"[{Ad}] giriş başarısız.");
    }

    public async Task ServisGiris(string email, string sifre)
    {
        var konum = await FormGonder("/Servis/Login", "/Servis/Login", new Dictionary<string, string?> { ["email"] = email, ["sifre"] = sifre });
        if (!konum.Contains("/Servis", StringComparison.OrdinalIgnoreCase) || konum.Contains("Login", StringComparison.OrdinalIgnoreCase))
            throw new Exception($"[{Ad}] servis portalı girişi başarısız.");
    }

    public void Dispose() => _http.Dispose();
}

/// <summary>API: yalnızca okuma (varlık kontrolü), demo modu doğrulaması ve operatör hesabı oluşturma.</summary>
public sealed class Api : IDisposable
{
    private readonly HttpClient _http;

    public Api(string temelUrl, string anahtar)
    {
        _http = new HttpClient { BaseAddress = new Uri(temelUrl), Timeout = TimeSpan.FromSeconds(60) };
        _http.DefaultRequestHeaders.Add("X-Api-Key", anahtar);
    }

    public async Task<JsonElement> Al(string yol)
    {
        var r = await _http.GetAsync(yol);
        var govde = await r.Content.ReadAsStringAsync();
        if (!r.IsSuccessStatusCode) throw new Exception($"API GET {yol} -> {(int)r.StatusCode}: {govde}");
        return JsonDocument.Parse(govde).RootElement.Clone();
    }

    public async Task<List<JsonElement>> Liste(string yol) => (await Al(yol)).EnumerateArray().ToList();

    public async Task Gonder(string yol, object govde)
    {
        var r = await _http.PostAsync(yol, new StringContent(JsonSerializer.Serialize(govde), Encoding.UTF8, "application/json"));
        if (!r.IsSuccessStatusCode) throw new Exception($"API POST {yol} -> {(int)r.StatusCode}: {await r.Content.ReadAsStringAsync()}");
    }

    public void Dispose() => _http.Dispose();
}

public static class Json
{
    public static string S(this JsonElement e, string ad) =>
        e.TryGetProperty(ad, out var v) && v.ValueKind != JsonValueKind.Null ? v.ToString() : "";
    public static int I(this JsonElement e, string ad) =>
        e.TryGetProperty(ad, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetInt32() : 0;
    public static int? IN(this JsonElement e, string ad) =>
        e.TryGetProperty(ad, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetInt32() : null;
    public static bool B(this JsonElement e, string ad) =>
        e.TryGetProperty(ad, out var v) && v.ValueKind == JsonValueKind.True;
}
