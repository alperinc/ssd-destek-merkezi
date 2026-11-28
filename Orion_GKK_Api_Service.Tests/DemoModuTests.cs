using Xunit;
using System.Globalization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Orion_GKK_Api_Service.Middleware;
using Orion_GKK_UI.ModelBinding;
using UiDemo = Orion_GKK_UI.Demo;

namespace Orion_GKK_Api_Service.Tests;

public class DemoKorumasiTests
{
    private static DemoAyarlari Acik() => new() { Enabled = true };

    [Fact]
    public void Demo_kapaliyken_her_veritabanina_izin_verir()
    {
        var ex = Record.Exception(() => DemoKorumasi.VeritabaniniDogrula(
            new DemoAyarlari { Enabled = false }, "Server=.;Initial Catalog=GercekVeri;Trusted_Connection=True"));
        Assert.Null(ex);
    }

    [Theory]
    [InlineData("Server=.;Initial Catalog=OrionSSD_Demo;Trusted_Connection=True")]
    [InlineData("Server=.;Database=orionssd_demo;Trusted_Connection=True")]
    public void Demo_acikken_Demo_sonekli_veritabanina_izin_verir(string baglanti)
    {
        Assert.Null(Record.Exception(() => DemoKorumasi.VeritabaniniDogrula(Acik(), baglanti)));
    }

    [Theory]
    [InlineData("Server=.;Initial Catalog=OrionSSD;Trusted_Connection=True")]
    [InlineData("Server=.;Initial Catalog=OrionSSD_Demo_Yedek;Trusted_Connection=True")]
    [InlineData("Server=.;Trusted_Connection=True")]
    [InlineData("")]
    public void Demo_acikken_demo_olmayan_veritabaninda_baslamaz(string baglanti)
    {
        Assert.Throws<InvalidOperationException>(() => DemoKorumasi.VeritabaniniDogrula(Acik(), baglanti));
    }
}

public class DemoEngelKurallariTests
{
    [Theory]
    [InlineData("DELETE", "/api/SsdBildirim/5")]
    [InlineData("POST", "/api/OperatorKullanici")]
    [InlineData("PUT", "/api/OperatorKullanici/sifre")]
    [InlineData("POST", "/api/ServisPortal/kullanici")]
    [InlineData("PUT", "/api/ServisPortal/kullanici/sifre")]
    [InlineData("POST", "/api/ServisPortal/form/3/resim")]
    [InlineData("POST", "/api/ServisPortal/push/abone")]
    [InlineData("POST", "/api/SsdDurum")]
    [InlineData("POST", "/api/FileImage")]
    public void Riskli_istekler_engellenir(string metot, string yol)
    {
        Assert.NotNull(DemoEngelMiddleware.EngelMesaji(metot, yol));
    }

    [Theory]
    [InlineData("GET", "/api/SsdBildirim")]
    [InlineData("POST", "/api/OperatorKullanici/login")]
    [InlineData("POST", "/api/ServisPortal/login")]
    [InlineData("POST", "/api/SsdBildirim")]
    [InlineData("PUT", "/api/SsdBildirim")]
    [InlineData("POST", "/api/ServisPortal/form")]
    [InlineData("PUT", "/api/ServisPortal/form/anket")]
    [InlineData("DELETE", "/swagger/index.html")]
    public void Normal_is_akisi_istekleri_gecer(string metot, string yol)
    {
        Assert.Null(DemoEngelMiddleware.EngelMesaji(metot, yol));
    }
}

public class ArayuzDemoTests
{
    [Theory]
    [InlineData("/ssdbildirim/delete/5", true)]
    [InlineData("/ssdiade/delete", true)]
    [InlineData("/ssdurun/delete/12", true)]
    [InlineData("/ssdbildirim/detay/5", false)]
    [InlineData("/deleted/rapor", false)]
    public void Silme_yollari_idli_veya_idsiz_taninir(string yol, bool beklenen)
    {
        Assert.Equal(beklenen, UiDemo.DemoMiddleware.SilmeYolu(yol));
    }
}

public class OndalikModelBinderTests
{
    private static async Task<object?> Bagla(string? deger, Type tip)
    {
        var meta = new EmptyModelMetadataProvider().GetMetadataForType(tip);
        var ctx = new DefaultModelBindingContext
        {
            ModelName = "x",
            ModelMetadata = meta,
            ModelState = new ModelStateDictionary(),
            ValueProvider = new SimpleValueProvider(deger),
        };
        await new OndalikModelBinder().BindModelAsync(ctx);
        return ctx.Result.IsModelSet ? ctx.Result.Model : "HATA";
    }

    [Theory]
    [InlineData("1250.50", 1250.50)]   // tarayıcının type="number" biçimi
    [InlineData("1250,50", 1250.50)]   // Türkçe yazım
    [InlineData("1.250,50", 1250.50)]  // Türkçe binlik ayırıcılı
    [InlineData("12.5", 12.5)]
    public async Task Ondalik_kulturden_bagimsiz_baglanir(string girdi, double beklenen)
    {
        var eski = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR"); // hata tr kültüründe ortaya çıkıyordu
        try { Assert.Equal((decimal)beklenen, await Bagla(girdi, typeof(decimal?))); }
        finally { CultureInfo.CurrentCulture = eski; }
    }

    [Fact]
    public async Task Bos_deger_nullable_icin_null_olur()
    {
        Assert.Null(await Bagla("", typeof(decimal?)));
    }

    [Fact]
    public async Task Gecersiz_deger_hata_olur()
    {
        Assert.Equal("HATA", await Bagla("abc", typeof(decimal)));
    }

    private sealed class SimpleValueProvider : IValueProvider
    {
        private readonly string? _deger;
        public SimpleValueProvider(string? deger) => _deger = deger;
        public bool ContainsPrefix(string prefix) => true;
        public ValueProviderResult GetValue(string key) => _deger == null ? ValueProviderResult.None : new ValueProviderResult(_deger);
    }
}
