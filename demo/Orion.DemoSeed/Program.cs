using System.Globalization;
using System.Text;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Orion.DemoSeed;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;

string Ortam(string ad) => Environment.GetEnvironmentVariable(ad) is { Length: > 0 } v ? v : throw new Exception($"Ortam değişkeni eksik: {ad}");
var uiUrl = Ortam("DEMO_UI_URL");
var apiUrl = Ortam("DEMO_API_URL");
var baglanti = Ortam("DEMO_BAGLANTI");
var hesap = new Dictionary<string, (string Email, string Sifre, string Rol)>
{
    ["Yonetici"] = ("demo", Ortam("DEMO_SIFRE_YONETICI"), "Admin"),
    ["Calisan"] = ("ayse.yildiz@example.com", Ortam("DEMO_SIFRE_CALISAN"), "User"),
    ["Izleyici"] = ("izleyici@example.com", Ortam("DEMO_SIFRE_IZLEYICI"), "Izleyici"),
};
const string teknisyenEmail = "teknisyen@example.com";
const string teknisyenAd = "Can Bulut";
var teknisyenSifre = Ortam("DEMO_SIFRE_TEKNISYEN");

void Log(string m) => Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {m}");
var sayac = new Dictionary<string, (int Eklenen, int Atlanan)>();
void Say(string tur, bool eklendi)
{
    sayac.TryGetValue(tur, out var s);
    sayac[tur] = eklendi ? (s.Eklenen + 1, s.Atlanan) : (s.Eklenen, s.Atlanan + 1);
}

// ---------------------------------------------------------------- 0) Güvenlik kontrolleri
var sb = new SqlConnectionStringBuilder(baglanti);
if (!sb.InitialCatalog.EndsWith("_Demo", StringComparison.OrdinalIgnoreCase))
    throw new Exception("Güvenlik: hedef veritabanı adı _Demo ile bitmiyor.");

using var api = new Api(apiUrl, Ortam("DEMO_API_KEY"));
var durum = await api.Al("/api/Demo/durum");
if (!durum.B("demo") || !durum.B("hazirlik"))
    throw new Exception("API demo HAZIRLIK kipinde değil. Önce: Demo.ps1 baslat -Hazirlik");
Log($"API demo/hazırlık kipinde. Hedef: {sb.InitialCatalog}");

var (senaryolar, musteriler, iadeler) = Senaryolar.Uret();
Log($"{senaryolar.Count} senaryo, {musteriler.Count} müşteri, {iadeler.Count} iade planlandı.");

// ---------------------------------------------------------------- 1) Operatör hesapları (API: şifre API'de hash'lenir)
var mevcutOp = (await api.Liste("/api/OperatorKullanici")).Select(x => x.S("ok_email").ToLowerInvariant()).ToHashSet();
foreach (var (_, h) in hesap)
{
    if (mevcutOp.Contains(h.Email)) { Say("Operatör hesabı", false); continue; }
    await api.Gonder("/api/OperatorKullanici", new { ok_email = h.Email, sifre = h.Sifre, ok_rol = h.Rol, ok_dil = "tr" });
    Say("Operatör hesabı", true);
}

using var yonetici = new UiOturum(uiUrl, "Yönetici");
await yonetici.OperatorGiris(hesap["Yonetici"].Email, hesap["Yonetici"].Sifre);
using var calisan = new UiOturum(uiUrl, "Çalışan");
await calisan.OperatorGiris(hesap["Calisan"].Email, hesap["Calisan"].Sifre);
Log("Yönetici ve çalışan oturumları açıldı.");

// ---------------------------------------------------------------- 2) Tanımlar (yönetici, arayüz formlarıyla)
async Task Tanim(string tur, string listeYolu, string alan, string formYolu, IEnumerable<(string Anahtar, Dictionary<string, string?> Form)> kayitlar)
{
    var mevcut = (await api.Liste(listeYolu)).Select(x => x.S(alan)).ToHashSet(StringComparer.OrdinalIgnoreCase);
    foreach (var (anahtar, form) in kayitlar)
    {
        if (mevcut.Contains(anahtar)) { Say(tur, false); continue; }
        await yonetici.FormGonder(formYolu, formYolu, form);
        Say(tur, true);
    }
}
D F(params (string K, string? V)[] a) => new(a.ToDictionary(x => x.K, x => x.V));

await Tanim("Sebep", "/api/SsdTip", "tip_ad", "/SsdTip/Create",
    Katalog.Sebepler.Select(s => (s.Ad, (Dictionary<string, string?>)F(("tip_ad", s.Ad), ("tip_acik", s.Aciklama)))));
await Tanim("Teşhis", "/api/SsdTeshis", "teshis_ad", "/SsdTeshis/Create",
    Katalog.Teshisler.Select(t => (t, (Dictionary<string, string?>)F(("teshis_ad", t)))));
await Tanim("Yapı tipi", "/api/SsdYapiTip", "yapi_ad", "/SsdYapiTip/Create",
    Katalog.YapiTipleri.Select(t => (t, (Dictionary<string, string?>)F(("yapi_ad", t)))));
await Tanim("Yönlendiren", "/api/SsdYonlendiren", "yon_kod", "/SsdYonlendiren/Create",
    Katalog.Yonlendirenler.Select(y => (y.Kod, (Dictionary<string, string?>)F(("yon_cari", y.Cari), ("yon_kod", y.Kod)))));
await Tanim("Personel", "/api/SsdPersonel", "personel_ad", "/SsdPersonel/Create",
    Katalog.Personeller.Select(p => (p, (Dictionary<string, string?>)F(("personel_ad", p)))));
await Tanim("Ürün", "/api/SsdUrun", "urun_kod", "/SsdUrun/Create",
    Katalog.Urunler.Select(u => (u.Kod, (Dictionary<string, string?>)F(("urun_ad", u.Ad), ("urun_kod", u.Kod)))));
await Tanim("Servis", "/api/SsdServis", "servis_adi", "/SsdServis/Create",
    Katalog.Servisler.Select(s => (s.Ad, (Dictionary<string, string?>)F(("servis_adi", s.Ad), ("servis_il", s.Il), ("servis_tel", s.Tel),
        ("servis_bilgi", s.Adres), ("servis_statu", s.Statu), ("servis_bilgi2", s.Not)))));
await Tanim("Müşteri", "/api/SsdMusteri", "mus_tel", "/SsdMusteri/Create",
    musteriler.Select(m => (m.Tel, (Dictionary<string, string?>)F(("mus_isim", m.Isim), ("mus_tel", m.Tel), ("mus_il", m.Il), ("mus_ilce", m.Ilce), ("mus_adres", m.Adres)))));

async Task<Dictionary<string, int>> Harita(string yol, string anahtar, string id) =>
    (await api.Liste(yol)).GroupBy(x => x.S(anahtar)).ToDictionary(g => g.Key, g => g.First().I(id), StringComparer.OrdinalIgnoreCase);
var sebepId = await Harita("/api/SsdTip", "tip_ad", "tip_id");
var teshisId = await Harita("/api/SsdTeshis", "teshis_ad", "teshis_id");
var yapiId = await Harita("/api/SsdYapiTip", "yapi_ad", "yapi_id");
var yonId = await Harita("/api/SsdYonlendiren", "yon_cari", "yon_id");
var personelId = await Harita("/api/SsdPersonel", "personel_ad", "personel_id");
var urunId = await Harita("/api/SsdUrun", "urun_kod", "urun_id");
var servisId = await Harita("/api/SsdServis", "servis_adi", "servis_id");
var musteriId = await Harita("/api/SsdMusteri", "mus_tel", "mus_id");

// ---------------------------------------------------------------- 3) Teknisyen hesabı (yönetici, Servis Kullanıcıları formu)
var tekServisId = servisId[Katalog.TeknisyenServis];
var skVar = (await api.Liste("/api/ServisPortal/kullanicilar")).Any(x => x.S("sk_email").Equals(teknisyenEmail, StringComparison.OrdinalIgnoreCase));
if (!skVar)
    await yonetici.FormGonder("/ServisKullanici/Index", "/ServisKullanici/Ekle",
        F(("sk_servis_id", tekServisId.ToString()), ("sk_ad", teknisyenAd), ("sk_email", teknisyenEmail), ("sifre", teknisyenSifre)));
Say("Teknisyen hesabı", !skVar);
using var teknisyen = new UiOturum(uiUrl, "Teknisyen");
await teknisyen.ServisGiris(teknisyenEmail, teknisyenSifre);
Log("Teknisyen portal oturumu açıldı.");

// ---------------------------------------------------------------- 4) Senaryolar (kronolojik; çalışan oturumu)
string Anahtar(int musId, DateTime tarih, int urun, string aciklama) => $"{musId}|{tarih:yyyy-MM-dd}|{urun}|{aciklama}";
async Task<Dictionary<string, JsonElement>> Bildirimler() =>
    (await api.Liste("/api/SsdBildirim")).GroupBy(b => Anahtar(b.I("bil_musteri"),
        DateTime.Parse(b.S("bil_tarih"), CultureInfo.InvariantCulture), b.I("bil_urun"), b.S("bil_aciklama")))
        .ToDictionary(g => g.Key, g => g.First());

var bildirimler = await Bildirimler();
var bugun = DateTime.Today;
var senaryoBilId = new Dictionary<string, int>();

foreach (var s in senaryolar)
{
    var musId = musteriId[s.Musteri.Tel];
    var tarih = bugun.AddDays(-s.GunOnce);
    var anahtar = Anahtar(musId, tarih, urunId[s.UrunKod], s.Aciklama);

    if (!bildirimler.TryGetValue(anahtar, out var bil))
    {
        await calisan.FormGonder("/SsdBildirim/Create", "/SsdBildirim/Create", F(
            ("bil_musteri", musId.ToString()), ("bil_sebep", sebepId[s.Tip].ToString()), ("bil_urun", urunId[s.UrunKod].ToString()),
            ("bil_aciklama", s.Aciklama), ("bil_garanti", s.Garanti), ("bil_adet", s.Adet.ToString()),
            ("bil_tarih", tarih.ToString("yyyy-MM-dd")), ("bil_yapitip", yapiId[s.YapiTip].ToString()),
            ("bil_yonlendiren", yonId[s.Yonlendiren].ToString()), ("bil_isim", "SSD"), ("bil_durum", "2")));
        bildirimler = await Bildirimler();
        bil = bildirimler[anahtar];
        Say("Bildirim", true);
    }
    else Say("Bildirim", false);

    int bilId = bil.I("bil_id");
    string bilIsim = bil.S("bil_isim");
    senaryoBilId[s.Etiket] = bilId;

    for (int k = 0; k < s.Aksiyonlar.Count; k++)
    {
        var plan = s.Aksiyonlar[k];
        var mevcut = (await api.Liste($"/api/SsdAksiyon/GetByBilId/{bilId}")).OrderBy(a => a.I("aks_id")).ToList();
        if (mevcut.Count <= k)
        {
            var form = F(("Aksiyon.bil_id", bilId.ToString()), ("Aksiyon.aks_durum", bilIsim),
                ("Aksiyon.aks_secim", plan.Servis ? "1" : "2"), ("Aksiyon.aks_personel_id", personelId[plan.Personel].ToString()),
                ("Aksiyon.aks_bilgi", plan.Bilgi), ("Aksiyon.aks_adet", plan.Adet.ToString()));
            if (plan.Servis) form["Aksiyon.aks_servis_id"] = servisId[plan.ServisAdi!].ToString();
            else form["Aksiyon.aks_urun_id"] = urunId[plan.KargoKod!].ToString();
            await calisan.FormGonder($"/SsdBildirim/Incele/{bilId}", $"/SsdBildirim/Incele/{bilId}", form);
            mevcut = (await api.Liste($"/api/SsdAksiyon/GetByBilId/{bilId}")).OrderBy(a => a.I("aks_id")).ToList();
            Say(plan.Servis ? "Aksiyon (servis)" : "Aksiyon (kargo)", true);
        }
        else Say(plan.Servis ? "Aksiyon (servis)" : "Aksiyon (kargo)", false);

        var aksId = mevcut[k].I("aks_id");
        if (plan.Form is { } fp)
        {
            var is_ = (await api.Liste($"/api/ServisPortal/isler/{tekServisId}")).First(x => x.I("aks_id") == aksId);
            var sfId = is_.IN("sf_id");
            if (sfId == null)
            {
                await teknisyen.FormGonder($"/Servis/Form?aksId={aksId}", "/Servis/Form", F(
                    ("sf_aksiyon_id", aksId.ToString()), ("sf_bildirim_id", bilId.ToString()),
                    ("sf_musteri_adsoyad", s.Musteri.Isim), ("sf_musteri_tel", s.Musteri.Tel),
                    ("sf_musteri_adres", $"{s.Musteri.Adres}, {s.Musteri.Ilce} / {s.Musteri.Il}"),
                    ("sf_urun_model", Katalog.Urunler.First(u => u.Kod == s.UrunKod).Ad), ("sf_satinalma_tarih", fp.SatinAlma),
                    ("sf_musteri_sikayeti", s.Aciklama), ("sf_ariza_aciklamasi", fp.Ariza),
                    ("sf_garanti_kapsaminda", fp.Garanti ? "true" : "false"), ("sf_hata_sebebi", fp.HataSebebi.ToString()),
                    ("sf_yapilan_hizmet", fp.Hizmet),
                    // Tarayıcının type="number" alanlarında gönderdiği biçim (nokta ayırıcı)
                    ("sf_yapilan_km", fp.Km.ToString(CultureInfo.InvariantCulture)),
                    ("sf_hizmet_tutari", fp.Tutar.ToString(CultureInfo.InvariantCulture)),
                    ("sf_sonuc_giderildi", fp.Giderildi ? "true" : "false"), ("sf_sonuc_aciklama", fp.SonucAciklama),
                    ("ts_imza_base64", Imza.DataUrl(teknisyenAd)), ("musteri_imza_base64", Imza.DataUrl(s.Musteri.Isim))));
                sfId = (await api.Liste($"/api/ServisPortal/isler/{tekServisId}")).First(x => x.I("aks_id") == aksId).IN("sf_id");
                Say("Servis formu", true);
            }
            else Say("Servis formu", false);

            if (fp.Anket is { } an)
            {
                var takip = (await api.Liste("/api/ServisPortal/takip")).First(x => x.I("sf_id") == sfId);
                if (!takip.B("anket_dolu"))
                {
                    await yonetici.FormGonder($"/ServisTakip/Detay?sfId={sfId}", "/ServisTakip/Anket", F(
                        ("sf_id", sfId.ToString()), ("sf_ucret_alindi", an.UcretAlindi ? "true" : "false"),
                        ("sf_servis_memnun", an.ServisMemnun ? "true" : "false"), ("sf_urun_memnun", an.UrunMemnun ? "true" : "false"),
                        ("sf_tavsiye_eder", an.TavsiyeEder ? "true" : "false")));
                    Say("Anket", true);
                }
                else Say("Anket", false);
            }
        }
    }

    if (s.Kapama is { } kp)
    {
        var guncel = await api.Al($"/api/SsdBildirim/{bilId}");
        if (guncel.I("bil_durum") != 5)
        {
            await calisan.FormGonder($"/SsdBildirim/Kapama/{bilId}", $"/SsdBildirim/Kapama/{bilId}",
                F(("bil_kapamanotu", kp.Not), ("teshis_id", teshisId[kp.Teshis].ToString())));
            Say("Kapama", true);
        }
        else Say("Kapama", false);
    }
}
Log("Senaryolar işlendi.");

// ---------------------------------------------------------------- 5) İadeler (çalışan, İade formu)
var mevcutIade = (await api.Liste("/api/SsdIade"))
    .Select(x => $"{x.S("iade_servis")}|{x.S("iade_gelen")}|{DateTime.Parse(x.S("iade_tarih"), CultureInfo.InvariantCulture):yyyy-MM-dd}").ToHashSet();
foreach (var i in iadeler)
{
    var t = bugun.AddDays(-i.GunOnce);
    if (mevcutIade.Contains($"{i.Servis}|{i.Gelen}|{t:yyyy-MM-dd}")) { Say("İade", false); continue; }
    await calisan.FormGonder("/SsdIade/Create", "/SsdIade/Create", F(
        ("iade_servis", i.Servis), ("iade_gelen", i.Gelen), ("iade_gelenadet", i.GelenAdet.ToString()),
        ("iade_giden", i.Giden), ("iade_gidenadet", i.GidenAdet.ToString()), ("iade_tarih", t.ToString("yyyy-MM-dd")),
        ("iade_bilgi", i.Bilgi)));
    Say("İade", true);
}

// ---------------------------------------------------------------- 6) Tarihleri geçmişe dağıt (YALNIZCA demo veritabanında)
// Formlar işlem anını "şimdi" olarak yazar; tüm işlemler aynı dakikada yapıldığı için zaman damgaları
// iş tarihleriyle tutarlı biçimde (oluşturma -> aksiyon -> form -> kapama) geçmişe yayılır.
await using (var db = new SqlConnection(baglanti))
{
    await db.OpenAsync();
    async Task<int> Calistir(string sql, params (string, object?)[] p)
    {
        await using var cmd = new SqlCommand(sql, db);
        foreach (var (k, v) in p) cmd.Parameters.AddWithValue(k, v ?? DBNull.Value);
        return await cmd.ExecuteNonQueryAsync();
    }
    async Task<List<int>> Idler(string sql, int id)
    {
        await using var cmd = new SqlCommand(sql, db);
        cmd.Parameters.AddWithValue("@id", id);
        var l = new List<int>();
        await using var rd = await cmd.ExecuteReaderAsync();
        while (await rd.ReadAsync()) l.Add(rd.GetInt32(0));
        return l;
    }
    await using (var kontrol = new SqlCommand("SELECT DB_NAME()", db))
        if (!((string)(await kontrol.ExecuteScalarAsync())!).EndsWith("_Demo", StringComparison.OrdinalIgnoreCase))
            throw new Exception("Güvenlik: bağlı veritabanı _Demo değil.");

    var simdi = DateTime.Now;
    DateTime Mesai(DateTime t)
    {
        if (t.DayOfWeek == DayOfWeek.Sunday) t = t.Date.AddDays(1).AddHours(9).AddMinutes(t.Minute);
        if (t.Hour < 9) t = t.Date.AddHours(9).AddMinutes(t.Minute);
        if (t.Hour >= 18) t = t.Date.AddDays(1).AddHours(9).AddMinutes(t.Minute);
        if (t.DayOfWeek == DayOfWeek.Sunday) t = t.AddDays(1);
        return t;
    }

    int guncellenen = 0;
    foreach (var s in senaryolar)
    {
        int bilId = senaryoBilId[s.Etiket];
        var r = new Random(s.Etiket.Aggregate(Senaryolar.Tohum, (h, c) => unchecked(h * 31 + c)));
        var bilTarih = bugun.AddDays(-s.GunOnce);

        // 1) İdeal olay zinciri: oluşturma (bildirim günü) -> aksiyon -> [form] -> ... -> kapama, mesai içinde
        var olaylar = new List<(string Tur, int K, DateTime T)> { ("olustur", -1, bilTarih.AddHours(9).AddMinutes(r.Next(0, 8 * 60))) };
        for (int k = 0; k < s.Aksiyonlar.Count; k++)
        {
            olaylar.Add(("aksiyon", k, Mesai(olaylar[^1].T.AddHours(r.Next(2, 40)).AddMinutes(r.Next(0, 60)))));
            if (s.Aksiyonlar[k].Form != null) olaylar.Add(("form", k, Mesai(olaylar[^1].T.AddHours(r.Next(18, 72)).AddMinutes(r.Next(0, 60)))));
        }
        if (s.Kapama != null) olaylar.Add(("kapama", -1, Mesai(olaylar[^1].T.AddHours(r.Next(6, 96)).AddMinutes(r.Next(0, 60)))));

        // 2) Zincir şimdiyi aşıyorsa sırayı koruyarak [bildirim günü, şimdi-15 dk] aralığına sıkıştır
        var ust = simdi.AddMinutes(-15);
        if (ust <= bilTarih) ust = bilTarih.AddMinutes(1 + olaylar.Count); // gece yarısından hemen sonra çalıştırılırsa
        if (olaylar[^1].T > ust)
        {
            var alt = olaylar[0].T < ust ? olaylar[0].T : bilTarih.AddMinutes(Math.Max(0, (ust - bilTarih).TotalMinutes / 2));
            if (alt > ust) alt = bilTarih;
            double kaynak = Math.Max(1, (olaylar[^1].T - olaylar[0].T).TotalMinutes), hedef = (ust - alt).TotalMinutes;
            var t0Ideal = olaylar[0].T;
            olaylar = olaylar.Select((o, i) => (o.Tur, o.K, alt.AddMinutes(hedef * (o.T - t0Ideal).TotalMinutes / kaynak + i * 0.01))).ToList();
        }

        var zamanlar = olaylar.Where(o => o.Tur != "form").Select(o => o.T).ToList(); // log sırası: oluşturma, her aksiyon, kapama
        var aksZaman = olaylar.Where(o => o.Tur == "aksiyon").Select(o => o.T).ToList();
        var formZaman = olaylar.Where(o => o.Tur == "form").ToDictionary(o => o.K, o => o.T);
        DateTime? kapanis = s.Kapama != null ? olaylar[^1].T : null;

        var aksIdler = await Idler("SELECT aks_id FROM SSD_AKSIYON WHERE bil_id=@id ORDER BY aks_id", bilId);
        for (int k = 0; k < aksIdler.Count && k < aksZaman.Count; k++)
        {
            guncellenen += await Calistir("UPDATE SSD_AKSIYON SET aks_tarih=@t WHERE aks_id=@a", ("@t", aksZaman[k]), ("@a", aksIdler[k]));
            if (formZaman.TryGetValue(k, out var ft))
                guncellenen += await Calistir("UPDATE SSD_SERVIS_FORM SET sf_tarih=@t, sf_olusturma=@t WHERE sf_aksiyon_id=@a", ("@t", ft), ("@a", aksIdler[k]));
        }
        var logIdler = await Idler("SELECT log_id FROM SSD_BILDIRIM_LOG WHERE bil_id=@id ORDER BY log_id", bilId);
        for (int k = 0; k < logIdler.Count && k < zamanlar.Count; k++)
            guncellenen += await Calistir("UPDATE SSD_BILDIRIM_LOG SET log_tarih=@t WHERE log_id=@l", ("@t", zamanlar[k]), ("@l", logIdler[k]));
        guncellenen += await Calistir("UPDATE SSD_BILDIRIM SET bil_akstarih=@a, bildirim_kaptarih=@k WHERE bil_id=@id",
            ("@a", aksZaman.Count > 0 ? aksZaman[0].Date : null), ("@k", kapanis?.Date), ("@id", bilId));
    }
    guncellenen += await Calistir("UPDATE SSD_OPERATOR_KULLANICI SET ok_olusturma = DATEADD(day, -200, CAST(GETDATE() AS date))");
    guncellenen += await Calistir("UPDATE SSD_SERVIS_KULLANICI SET sk_olusturma = DATEADD(day, -190, CAST(GETDATE() AS date))");

    // Numaralar tarih yılına göre (yıl dönümünde çalıştırılırsa SSD-YYYY ve SF-YYYY tutarlı kalsın)
    guncellenen += await Calistir(@"
;WITH n AS (
    SELECT bil_id, bil_isim, CONCAT('SSD-', YEAR(bil_tarih), '-', FORMAT(ROW_NUMBER() OVER (PARTITION BY YEAR(bil_tarih) ORDER BY bil_id), '000')) AS yeni
    FROM SSD_BILDIRIM)
UPDATE a SET a.aks_durum = n.yeni FROM SSD_AKSIYON a JOIN n ON a.bil_id = n.bil_id WHERE a.aks_durum <> n.yeni;
;WITH n AS (
    SELECT bil_id, CONCAT('SSD-', YEAR(bil_tarih), '-', FORMAT(ROW_NUMBER() OVER (PARTITION BY YEAR(bil_tarih) ORDER BY bil_id), '000')) AS yeni
    FROM SSD_BILDIRIM)
UPDATE b SET b.bil_isim = n.yeni FROM SSD_BILDIRIM b JOIN n ON b.bil_id = n.bil_id WHERE b.bil_isim <> n.yeni;
;WITH n AS (
    SELECT sf_id, CONCAT('SF-', YEAR(sf_tarih), '-', FORMAT(ROW_NUMBER() OVER (PARTITION BY YEAR(sf_tarih) ORDER BY sf_tarih, sf_id), '0000')) AS yeni
    FROM SSD_SERVIS_FORM)
UPDATE f SET f.sf_no = n.yeni FROM SSD_SERVIS_FORM f JOIN n ON f.sf_id = n.sf_id WHERE ISNULL(f.sf_no,'') <> n.yeni;");
    Log($"Tarihler geçmişe dağıtıldı ({guncellenen} satır güncellendi).");
}

// ---------------------------------------------------------------- 7) Özet ve senaryo haritası
Console.WriteLine();
Console.WriteLine("Tür                    Eklenen  Atlanan(var)");
foreach (var (tur, (e, a)) in sayac) Console.WriteLine($"{tur,-22} {e,7}  {a,7}");

var sonListe = (await api.Liste("/api/SsdBildirim")).ToDictionary(x => x.I("bil_id"));
var harita = new StringBuilder("Etiket | Bildirim | Durum | Müşteri | Not\n");
foreach (var s in senaryolar.Where(x => x.Etiket.StartsWith("SNR")).OrderBy(x => x.Etiket))
{
    var b = sonListe[senaryoBilId[s.Etiket]];
    harita.AppendLine($"{s.Etiket} | {b.S("bil_isim")} | {s.Durum} | {s.Musteri.Isim} | {s.Not}");
}
var yerel = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".yerel");
Directory.CreateDirectory(yerel);
File.WriteAllText(Path.Combine(yerel, "senaryo-haritasi.txt"), harita.ToString(), new UTF8Encoding(true));
Console.WriteLine();
Console.Write(harita);
Log("Hazırlık tamamlandı.");

sealed class D : Dictionary<string, string?>
{
    public D(Dictionary<string, string?> d) : base(d) { }
}
