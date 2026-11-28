namespace Orion.DemoSeed;

/// <summary>
/// Deterministik (sabit tohumlu) senaryo üretimi. Tarihler çalıştırıldığı güne göre görelidir (GunOnce).
/// Elle kurgulanmış sunum senaryoları "SNR-" ile, üretilenler "GEN-" ile etiketlenir.
/// </summary>
public static class Senaryolar
{
    public const int Tohum = 2026;

    public static (List<Senaryo> Liste, List<Musteri> Musteriler, List<Iade> Iadeler) Uret()
    {
        var r = new Random(Tohum);
        var musteriler = Katalog.Musteriler(r);
        var liste = new List<Senaryo>();

        Musteri MusteriIl(string il, int sira) => musteriler.Where(x => x.M.Il == il && x.YapiTip == null).Select(x => x.M).ElementAt(sira);
        Musteri Isletme(string ad) => musteriler.First(x => x.M.Isim == ad).M;
        string Cikar(string sebep, int i) => Katalog.SebepDetay[sebep].Sikayetler[i % Katalog.SebepDetay[sebep].Sikayetler.Length];

        // ---- Sunum senaryoları ----
        // SNR-01: bugün açılmış, henüz aksiyon alınmamış (CANLI: İncele -> servis aksiyonu)
        liste.Add(new("SNR-01", MusteriIl("İstanbul", 0), "GRZ-360", "Sesli Çalışma", "Konut", "Çağrı Merkezi",
            Cikar("Sesli Çalışma", 0), "Var", 1, 0, new(), null, "CANLI: İncele ekranından servis aksiyonu ekleyin."));

        // SNR-02: servise yönlendirilmiş, teknisyen formu bekliyor (CANLI: mobil portaldan hizmet formu)
        liste.Add(new("SNR-02", MusteriIl("İstanbul", 1), "YSZ-150", "Sızıntı / Su Kaçağı", "Apartman", "Web Sitesi Formu",
            Cikar("Sızıntı / Su Kaçağı", 3), "Var", 1, 2,
            new() { new(true, Katalog.TeknisyenServis, null, 1, "Yerinde inceleme ve conta değişimi için servis yönlendirildi.", Katalog.CalisanPersonel, null) },
            null, "CANLI: Teknisyen olarak servis portalına girip hizmet formunu doldurun."));

        // SNR-03: form dolu ve sorun giderildi; anket ve kapama bekliyor (CANLI: anket + kapama)
        liste.Add(new("SNR-03", MusteriIl("İstanbul", 2), "GRZ-080", "Sesli Çalışma", "Konut", "Çağrı Merkezi",
            Cikar("Sesli Çalışma", 1), "Var", 1, 6,
            new() { new(true, Katalog.TeknisyenServis, null, 1, "Flotör ayarı için teknik servis randevusu oluşturuldu.", Katalog.CalisanPersonel,
                new(true, true, 1, "Flotör seviyesi yüksek ayarlanmış, taşma borusundan su akıyor.", "Flotör yeniden ayarlandı, dolum seviyesi test edildi.",
                    18.5m, 0m, "Dolum sesi kesildi, müşteri bilgilendirildi.", "Ağustos 2026", null)) },
            null, "CANLI: Servis Takip'ten anketi doldurup bildirimi kapatın."));

        // SNR-04: önce kargo, çözülmeyince servis; ücretsiz, anketli kapanış
        liste.Add(new("SNR-04", MusteriIl("İstanbul", 3), "GRZ-360", "Sızıntı / Su Kaçağı", "Konut", "Bayi: Kuzeykent Yapı Market",
            Cikar("Sızıntı / Su Kaçağı", 0), "Var", 1, 41,
            new() {
                new(false, null, "YDK-CNT-03", 1, "Yedek conta seti kargoyla gönderildi.", "Kerem Aydemir", null),
                new(true, Katalog.TeknisyenServis, null, 1, "Conta değişimi sorunu çözmedi; yerinde inceleme için servis yönlendirildi.", Katalog.CalisanPersonel,
                    new(true, true, 3, "Bağlantı rakoru aşınmış, conta tek başına yetersiz.", "Rakor ve conta birlikte değiştirildi, sızdırmazlık testi yapıldı.",
                        24.0m, 0m, "Sızıntı tamamen giderildi.", "Ocak 2026", new(false, true, true, true))) },
            new("Conta Aşınması", "Rakor ve conta yenilendi; iki haftalık takipte sızıntı tekrarlamadı."), "Kargo + servis, iki adımlı çözüm"));

        // SNR-05: ilk serviste giderilemedi, ikinci ziyaretle kapandı
        liste.Add(new("SNR-05", Isletme("Lalezar Butik Otel"), "DKN-700", "Montaj Sorunu", "Otel", "Saha Satış Ekibi",
            Cikar("Montaj Sorunu", 2), "Var", 3, 63,
            new() {
                new(true, Katalog.TeknisyenServis, null, 3, "Üç odadaki duş kanalı montajının kontrolü için servis yönlendirildi.", "Selin Korkmaz",
                    new(false, true, 1, "Zemin eğimi kanala doğru değil; şap düzeltmesi gerekiyor.", "Ölçüm yapıldı, şap düzeltmesi için otel teknik ekibine rapor verildi.",
                        16.0m, 0m, "Şap düzeltmesi sonrası ikinci ziyaret planlandı.", "Mayıs 2026", new(false, true, false, true))),
                new(true, Katalog.TeknisyenServis, null, 3, "Şap düzeltmesi sonrası montaj tamamlama ziyareti.", "Selin Korkmaz",
                    new(true, true, 1, "Şap düzeltilmiş, kanal yeniden konumlandırılabilir.", "Üç kanal yeniden monte edildi, su akış testi yapıldı.",
                        16.0m, 0m, "Tüm odalarda tahliye normal.", "Mayıs 2026", new(false, true, true, true))) },
            new("Hatalı Kurulum", "Zemin eğimi düzeltildi, kanallar yeniden monte edildi."), "Giderilemeyen ilk ziyaret + ikinci ziyaret"));

        // SNR-06: garanti dışı, ücretli servis
        liste.Add(new("SNR-06", MusteriIl("İstanbul", 4), "KKP-210", "Kırık / Hasarlı Ürün", "Konut", "Çağrı Merkezi",
            Cikar("Kırık / Hasarlı Ürün", 0), "Yok", 1, 27,
            new() { new(true, Katalog.TeknisyenServis, null, 1, "Garanti dışı; ücretli menteşe değişimi için servis yönlendirildi.", Katalog.CalisanPersonel,
                new(true, false, 2, "Menteşe pimi zorlanarak kırılmış.", "Menteşe takımı değiştirildi, kapak ayarı yapıldı.",
                    9.5m, 1250.50m, "Kapak sorunsuz çalışıyor; ücret tahsil edildi.", "Kasım 2024", new(true, true, true, false))) },
            new("Kullanım Hatası", "Garanti dışı ücretli menteşe değişimi yapıldı."), "Garanti dışı, ücretli servis (1.250,50 TL)"));

        // SNR-07: yanlış ürün, kargo ile değişim
        liste.Add(new("SNR-07", MusteriIl("Ankara", 0), "KPN-120", "Yanlış Ürün Gönderimi", "Konut", "Web Sitesi Formu",
            Cikar("Yanlış Ürün Gönderimi", 0), "Var", 1, 34,
            new() { new(false, null, "YDK-BSM-05", 1, "Doğru renk panel kargoyla gönderildi, yanlış ürün iade alındı.", "Tolga Erdem", null) },
            new("Eksik Parça Gönderimi", "Doğru ürün teslim edildi, yanlış ürün depoya iade edildi."), "Kargo ile değişim"));

        // ---- Üretilen senaryolar ----
        var agirlik = new (string Sebep, double A)[]
        {
            ("Sızıntı / Su Kaçağı", .25), ("Kırık / Hasarlı Ürün", .18), ("Eksik Parça", .12), ("Montaj Sorunu", .14),
            ("Sesli Çalışma", .12), ("Yanlış Ürün Gönderimi", .08), ("Kurulum Kontrol Talebi", .11),
        };
        string Sebep() { double x = r.NextDouble(), t = 0; foreach (var (s, a) in agirlik) { t += a; if (x <= t) return s; } return agirlik[0].Sebep; }
        string Yon() { double x = r.NextDouble(); return x < .38 ? "Çağrı Merkezi" : x < .58 ? "Web Sitesi Formu" : x < .70 ? "Bayi: Kuzeykent Yapı Market" : x < .82 ? "Bayi: Mavitaş Tesisat Market" : x < .93 ? "Saha Satış Ekibi" : "Sosyal Medya"; }
        string Personel() => r.NextDouble() < .4 ? Katalog.CalisanPersonel : Katalog.Personeller[1 + r.Next(3)];
        byte HataSebebi(string teshis) => teshis switch
        {
            "Hatalı Kurulum" or "Flotör Ayar Hatası" or "Sorun Tespit Edilmedi" => 1,
            "Kullanım Hatası" => 2,
            "Conta Aşınması" or "Kireçlenme" => 3,
            _ => 4
        };
        string[] aylar = { "Ocak", "Şubat", "Mart", "Nisan", "Mayıs", "Haziran", "Temmuz", "Ağustos", "Eylül", "Ekim", "Kasım", "Aralık" };
        var bugun = DateTime.Today;

        var bireysel = musteriler.Where(x => x.YapiTip == null).Select(x => x.M).OrderBy(_ => r.Next()).ToList();
        var isletmeler = musteriler.Where(x => x.YapiTip != null).ToList();
        int bi = 0, gen = 0;

        // Durum planı: 13 yeni (0-9 gün), 17 aksiyonda (3-28 gün), kalanlar çözülmüş (8-178 gün)
        var planlar = new List<(string Durum, int Gun)>();
        for (int i = 0; i < 12; i++) planlar.Add(("Yeni", r.Next(0, 10)));
        for (int i = 0; i < 16; i++) planlar.Add(("Aksiyonda", r.Next(3, 29)));
        for (int i = 0; i < 49; i++) planlar.Add(("Çözüldü", r.Next(8, 179)));

        foreach (var (durum, gun) in planlar)
        {
            var sebep = Sebep();
            var det = Katalog.SebepDetay[sebep];
            Musteri m; string yapi;
            if (r.NextDouble() < .14)
            {
                var (im, yt) = isletmeler[r.Next(isletmeler.Count)];
                m = im; yapi = yt!;
            }
            else
            {
                m = bireysel[bi++ % bireysel.Count];
                yapi = r.NextDouble() < .55 ? "Konut" : "Apartman";
            }
            var urun = det.Urunler[r.Next(det.Urunler.Length)];
            var garanti = r.NextDouble() < .8 ? "Var" : "Yok";
            var adet = yapi is "Konut" or "Apartman" ? 1 : r.Next(1, 5);
            var cozum = Katalog.Cozumler[sebep][r.Next(Katalog.Cozumler[sebep].Length)];
            Katalog.IlServis.TryGetValue(m.Il, out var servisAdi);
            bool kargoTercih = sebep is "Eksik Parça" or "Yanlış Ürün Gönderimi";
            bool servis = servisAdi != null && (kargoTercih ? r.NextDouble() < .15 : r.NextDouble() < .65);

            var aksiyonlar = new List<AksiyonPlan>();
            KapamaPlan? kapama = null;
            if (durum != "Yeni")
            {
                FormPlan? form = null;
                bool portal = servis && servisAdi == Katalog.TeknisyenServis;
                bool formVar = portal && (durum == "Çözüldü" || r.NextDouble() < .5);
                if (formVar)
                {
                    bool ucretli = garanti == "Yok";
                    decimal tutar = ucretli ? 350m + r.Next(0, 30) * 50m + (r.NextDouble() < .5 ? .50m : 0m) : 0m;
                    var satin = bugun.AddDays(-gun - r.Next(30, 400));
                    form = new FormPlan(true, garanti == "Var", HataSebebi(cozum.Teshis),
                        $"{cozum.Teshis} tespit edildi.", cozum.Kapama, Math.Round(3m + (decimal)r.NextDouble() * 38m, 1), tutar,
                        "Müşteri yapılan işlem hakkında bilgilendirildi.", $"{aylar[satin.Month - 1]} {satin.Year}",
                        durum == "Çözüldü" && r.NextDouble() < .75 ? new AnketPlan(ucretli, r.NextDouble() < .88, r.NextDouble() < .8, r.NextDouble() < .82) : null);
                }
                aksiyonlar.Add(servis
                    ? new AksiyonPlan(true, servisAdi, null, adet, cozum.ServisBilgi, Personel(), form)
                    : new AksiyonPlan(false, null, cozum.KargoKod, adet, cozum.KargoBilgi, Personel(), null));
                if (durum == "Çözüldü") kapama = new KapamaPlan(cozum.Teshis, cozum.Kapama);
            }
            liste.Add(new($"GEN-{++gen:D2}", m, urun, sebep, yapi, Yon(), det.Sikayetler[r.Next(det.Sikayetler.Length)],
                garanti, adet, gun, aksiyonlar, kapama, ""));
        }

        // Çalışan hesabının (Ayşe Yıldız) üzerinde bekleyen işler olsun
        int ayse = 0;
        for (int i = 0; i < liste.Count; i++)
        {
            var s = liste[i];
            if (s.Durum == "Aksiyonda" && s.Etiket.StartsWith("GEN") && ayse < 5)
            {
                var a = s.Aksiyonlar[0];
                liste[i] = s with { Aksiyonlar = new() { a with { Personel = Katalog.CalisanPersonel } } };
                ayse++;
            }
        }

        var iadeler = new List<Iade>
        {
            new("Mavikule Teknik Servis", "Gömme Rezervuar 3/6 L (arızalı)", 2, "Gömme Rezervuar 3/6 L (yeni)", 2, 12, "Üretim kaynaklı çatlak; garanti değişimi."),
            new("Mavikule Teknik Servis", "Yavaş Kapanan Klozet Kapağı (kırık)", 1, "Yavaş Kapanan Klozet Kapağı (yeni)", 1, 47, "Kargo hasarı tutanağıyla iade."),
            new("Ardıçlı Tesisat Servisi", "Kumanda Paneli Beyaz (yanlış renk)", 3, "Kumanda Paneli Siyah Mat", 3, 33, "Yanlış ürün gönderimi düzeltildi."),
            new("Sedefkent Teknik", "Yer Süzgeci 15x15 Krom (eksik parçalı)", 4, "Yer Süzgeci 15x15 Krom", 4, 75, "Toplu iade; koku kesici parça eksikliği."),
            new("Yeşilvadi Servis Noktası", "Gömme Rezervuar Slim 8 cm (hasarlı)", 1, "Gömme Rezervuar Slim 8 cm", 1, 96, "Montaj öncesi hasar tespiti."),
            new("Kumsallı Teknik Hizmetler", "Duş Kanalı 70 cm (ölçü uyumsuz)", 6, "Duş Kanalı 70 cm", 0, 21, "Otel projesi; değişim ürünleri sevkiyat bekliyor."),
            new("Gümüşdere Tesisat", "Yedek Flotör Seti (kullanılmamış)", 5, "-", 0, 128, "Fazla gönderilen yedek parçalar depoya iade edildi."),
        };

        return (liste.OrderByDescending(s => s.GunOnce).ThenBy(s => s.Etiket).ToList(), musteriler.Select(x => x.M).ToList(), iadeler);
    }
}
