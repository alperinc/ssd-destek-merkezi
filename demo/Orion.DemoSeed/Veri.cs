namespace Orion.DemoSeed;

// Tüm kişi, firma, adres ve telefonlar KURGUSALDIR.
// Telefonlar abone numarası "0" ile başlayacak biçimde üretilir (Türkiye numaralandırmasında geçersiz -> gerçek kişiye ait olamaz).
// E-postalar example.com alan adındadır.

public record Musteri(string Isim, string Tel, string Il, string Ilce, string Adres);
public record Servis(string Ad, string Il, string Tel, string Adres, string Statu, string Not);
public record FormPlan(bool Giderildi, bool Garanti, byte HataSebebi, string Ariza, string Hizmet, decimal Km, decimal Tutar,
                       string SonucAciklama, string SatinAlma, AnketPlan? Anket);
public record AnketPlan(bool UcretAlindi, bool ServisMemnun, bool UrunMemnun, bool TavsiyeEder);
public record AksiyonPlan(bool Servis, string? ServisAdi, string? KargoKod, int Adet, string Bilgi, string Personel, FormPlan? Form);
public record KapamaPlan(string Teshis, string Not);

public record Senaryo(
    string Etiket, Musteri Musteri, string UrunKod, string Tip, string YapiTip, string Yonlendiren,
    string Aciklama, string Garanti, int Adet, int GunOnce, List<AksiyonPlan> Aksiyonlar, KapamaPlan? Kapama, string Not)
{
    public string Durum => Kapama != null ? "Çözüldü" : Aksiyonlar.Count > 0 ? "Aksiyonda" : "Yeni";
}

public record Iade(string Servis, string Gelen, int GelenAdet, string Giden, int GidenAdet, int GunOnce, string Bilgi);

public static class Katalog
{
    public static readonly (string Ad, string Aciklama)[] Sebepler =
    {
        ("Sızıntı / Su Kaçağı", "Ürün gövdesinde veya bağlantı noktasında su kaçağı"),
        ("Kırık / Hasarlı Ürün", "Teslimatta ya da kullanımda kırılma, çatlama"),
        ("Eksik Parça", "Ambalajdan eksik parça veya aparat çıkması"),
        ("Montaj Sorunu", "Kurulum sırasında ölçü uyumsuzluğu veya montaj hatası"),
        ("Sesli Çalışma", "Dolum ya da boşaltma sırasında ses, titreşim"),
        ("Yanlış Ürün Gönderimi", "Siparişten farklı model veya renk gönderilmesi"),
        ("Kurulum Kontrol Talebi", "Müşteri talebiyle yerinde kurulum kontrolü"),
    };

    public static readonly string[] Teshisler =
    {
        "Conta Aşınması", "Flotör Ayar Hatası", "Hatalı Kurulum", "Üretim Kaynaklı Çatlak", "Kargo Hasarı",
        "Eksik Parça Gönderimi", "Kullanım Hatası", "Kireçlenme", "Sorun Tespit Edilmedi",
    };

    public static readonly string[] YapiTipleri =
        { "Konut", "Apartman", "Otel", "Hastane", "Okul", "Alışveriş Merkezi", "Ofis Binası", "Spor Tesisi" };

    public static readonly (string Cari, string Kod)[] Yonlendirenler =
    {
        ("Çağrı Merkezi", "YON-001"), ("Web Sitesi Formu", "YON-002"), ("Bayi: Kuzeykent Yapı Market", "YON-003"),
        ("Bayi: Mavitaş Tesisat Market", "YON-004"), ("Saha Satış Ekibi", "YON-005"), ("Sosyal Medya", "YON-006"),
    };

    public const string CalisanPersonel = "Ayşe Yıldız";
    public static readonly string[] Personeller = { CalisanPersonel, "Kerem Aydemir", "Selin Korkmaz", "Tolga Erdem" };

    public static readonly (string Ad, string Kod)[] Urunler =
    {
        ("Gömme Rezervuar 3/6 L", "GRZ-360"),
        ("Gömme Rezervuar Slim 8 cm", "GRZ-080"),
        ("Yavaş Kapanan Klozet Kapağı", "KKP-210"),
        ("Standart Klozet Kapağı", "KKP-100"),
        ("Kumanda Paneli Beyaz", "KPN-110"),
        ("Kumanda Paneli Siyah Mat", "KPN-120"),
        ("Yer Süzgeci 15x15 Krom", "YSZ-150"),
        ("Duş Kanalı 70 cm", "DKN-700"),
        // Yedek parçalar (kargo aksiyonlarında gönderilir)
        ("Yedek Flotör Seti", "YDK-FLT-01"),
        ("Yedek Boşaltma Ventili", "YDK-BVN-02"),
        ("Yedek Conta Seti", "YDK-CNT-03"),
        ("Yedek Menteşe Takımı", "YDK-MNT-04"),
        ("Yedek Basma Mekanizması", "YDK-BSM-05"),
    };

    public const string TeknisyenServis = "Mavikule Teknik Servis";

    public static readonly Servis[] Servisler =
    {
        new(TeknisyenServis, "İstanbul", "0216 041 27 30", "Çamlıca Mah. Kestane Sok. No: 14, Üsküdar / İstanbul", "Aktif", "Hafta içi 08:30-18:30, cumartesi yarım gün"),
        new("Ardıçlı Tesisat Servisi", "Ankara", "0312 047 15 62", "Yıldızevler Mah. Ilgaz Cad. No: 8, Çankaya / Ankara", "Aktif", "Acil işler için aynı gün dönüş"),
        new("Sedefkent Teknik", "İzmir", "0232 058 33 19", "Bostanlı Mah. Martı Sok. No: 21, Karşıyaka / İzmir", "Aktif", "Ege bölgesi saha ekibi"),
        new("Yeşilvadi Servis Noktası", "Bursa", "0224 063 48 05", "Fethiye Mah. Çınar Sok. No: 5, Nilüfer / Bursa", "Aktif", "Toplu konut projeleri"),
        new("Kumsallı Teknik Hizmetler", "Antalya", "0242 072 19 44", "Güzeloba Mah. Yelken Cad. No: 32, Muratpaşa / Antalya", "Aktif", "Otel ve tesis bakımları"),
        new("Gümüşdere Tesisat", "Adana", "0322 081 26 70", "Reşatbey Mah. Narenciye Sok. No: 11, Seyhan / Adana", "Aktif", "Çukurova bölgesi"),
        new("Taşlıyol Teknik", "Trabzon", "0462 094 30 18", "Kemerkaya Mah. Fındık Sok. No: 3, Ortahisar / Trabzon", "Pasif", "Sözleşme yenileme sürecinde"),
    };

    static readonly string[] Adlar = { "Deniz", "Cem", "Zeynep", "Emre", "Elif", "Can", "Büşra", "Onur", "Gizem", "Barış", "Ece", "Serkan",
        "Derya", "Hakan", "Pınar", "Volkan", "Nazlı", "Ozan", "Seda", "Kaan", "İrem", "Uğur", "Merve", "Arda", "Tuğba", "Levent", "Aslı",
        "Batuhan", "Ceren", "Erkan", "Funda", "Gökhan", "Hande", "İlker", "Melis", "Nihat", "Özge", "Sinan", "Şebnem", "Tarık", "Yasemin",
        "Koray", "Defne", "Umut", "Sevgi", "Ebru", "Mert" };
    static readonly string[] Soyadlar = { "Aktaş", "Bayram", "Çetin", "Demirci", "Eren", "Güler", "Işık", "Karaca", "Kılıç", "Oral", "Özkan",
        "Polat", "Sarı", "Tekin", "Uysal", "Yalçın", "Yazıcı", "Zorlu", "Acar", "Bulut", "Coşkun", "Duman", "Ekinci", "Gündoğdu", "Kaplan",
        "Kocaman", "Önal", "Sezer", "Taşkın", "Ünlü", "Vural", "Yavuz" };

    static readonly (string Il, string[] Ilceler, double Agirlik)[] Iller =
    {
        ("İstanbul", new[] { "Kadıköy", "Üsküdar", "Beşiktaş", "Ataşehir", "Bakırköy" }, 0.34),
        ("Ankara", new[] { "Çankaya", "Keçiören", "Yenimahalle" }, 0.16),
        ("İzmir", new[] { "Karşıyaka", "Buca", "Konak" }, 0.13),
        ("Bursa", new[] { "Nilüfer", "Osmangazi" }, 0.09),
        ("Antalya", new[] { "Muratpaşa", "Konyaaltı" }, 0.09),
        ("Adana", new[] { "Seyhan", "Çukurova" }, 0.06),
        ("Kocaeli", new[] { "İzmit", "Gebze" }, 0.05),
        ("Eskişehir", new[] { "Tepebaşı", "Odunpazarı" }, 0.04),
        ("Trabzon", new[] { "Ortahisar" }, 0.04),
    };

    static readonly string[] Sokaklar = { "Akasya", "Begonya", "Çiğdem", "Defne", "Erguvan", "Fesleğen", "Gelincik", "Ihlamur", "Kardelen",
        "Leylak", "Manolya", "Nergis", "Papatya", "Sardunya", "Söğüt", "Yasemin", "Zambak", "Ladin", "Mimoza", "Ardıç" };
    static readonly string[] Mahalleler = { "Gülbahar", "Yeşiltepe", "Bahçelievler", "Cumhuriyet", "Fatih", "Güzelyalı", "Hürriyet",
        "Karşıyaka", "Mimar Sinan", "Ortaköy", "Selimiye", "Yenidoğan", "Barbaros", "İnönü", "Kazım Karabekir" };

    // İşletme müşterileri (yapı tipi otel, hastane vb. olan bildirimlerde kullanılır)
    static readonly (string Ad, string YapiTip)[] Isletmeler =
    {
        ("Lalezar Butik Otel", "Otel"), ("Kumru Tatil Köyü", "Otel"), ("Şifa Vadisi Tıp Merkezi", "Hastane"),
        ("Gökkuşağı Koleji", "Okul"), ("Mavi Kule Plaza Yönetimi", "Ofis Binası"), ("Yelken Spor Kulübü Tesisleri", "Spor Tesisi"),
        ("Çınaraltı AVM Teknik Müdürlüğü", "Alışveriş Merkezi"), ("Begonya Sitesi Yönetimi", "Apartman"),
    };

    public static List<(Musteri M, string? YapiTip)> Musteriler(Random r)
    {
        var liste = new List<(Musteri, string?)>();
        var kullanilanTel = new HashSet<string>();
        var kullanilanAd = new HashSet<string>();
        string Tel()
        {
            string t;
            do t = $"05{r.Next(30, 56)} 0{r.Next(10, 99)} {r.Next(10, 99)} {r.Next(10, 99)}"; while (!kullanilanTel.Add(t));
            return t;
        }
        (string, string) IlIlce()
        {
            double x = r.NextDouble(), t = 0;
            foreach (var (il, ilceler, ag) in Iller) { t += ag; if (x <= t) return (il, ilceler[r.Next(ilceler.Length)]); }
            return ("İstanbul", "Kadıköy");
        }
        string Adres(string ilce) =>
            $"{Mahalleler[r.Next(Mahalleler.Length)]} Mah. {Sokaklar[r.Next(Sokaklar.Length)]} Sok. No: {r.Next(1, 90)}" +
            (r.NextDouble() < 0.7 ? $" D: {r.Next(1, 24)}" : "");

        foreach (var (ad, yt) in Isletmeler)
        {
            var (il, ilce) = IlIlce();
            liste.Add((new Musteri(ad, Tel(), il, ilce, Adres(ilce)), yt));
        }
        while (liste.Count < 64)
        {
            var isim = $"{Adlar[r.Next(Adlar.Length)]} {Soyadlar[r.Next(Soyadlar.Length)]}";
            if (!kullanilanAd.Add(isim)) continue;
            var (il, ilce) = IlIlce();
            liste.Add((new Musteri(isim, Tel(), il, ilce, Adres(ilce)), null));
        }
        return liste;
    }

    // Sebep -> uygun ürünler ve şikâyet metinleri
    public static readonly Dictionary<string, (string[] Urunler, string[] Sikayetler)> SebepDetay = new()
    {
        ["Sızıntı / Su Kaçağı"] = (new[] { "GRZ-360", "GRZ-080", "YSZ-150", "DKN-700" }, new[] {
            "Rezervuar alt bağlantısından sürekli su sızıyor.", "Klozet arkasında damla damla su kaçağı var.",
            "Duş kanalı çevresinde zemine su yayılıyor.", "Süzgeç gövdesinin altından alt kata su iniyor." }),
        ["Kırık / Hasarlı Ürün"] = (new[] { "KKP-210", "KKP-100", "KPN-110", "KPN-120" }, new[] {
            "Kapak menteşesi kullanımın ilk haftasında kırıldı.", "Kutudan çatlak kumanda paneli çıktı.",
            "Kapak oturma yüzeyinde kılcal çatlak oluştu.", "Panel yüzeyinde darbe izi ve kırık var." }),
        ["Eksik Parça"] = (new[] { "GRZ-360", "KPN-110", "KKP-210", "YSZ-150" }, new[] {
            "Montaj vidaları ambalajdan çıkmadı.", "Kumanda paneli bağlantı aparatı eksik.",
            "Conta seti pakette bulunmuyor.", "Süzgeç koku kesici parçası eksik geldi." }),
        ["Montaj Sorunu"] = (new[] { "GRZ-360", "GRZ-080", "DKN-700", "KPN-120" }, new[] {
            "Rezervuar duvar ölçüsüne uymadı, montaj tamamlanamadı.", "Panel yuvasına tam oturmuyor, boşluk kalıyor.",
            "Duş kanalı zemin eğimiyle hizalanamadı.", "Usta montaj şablonunun eksik olduğunu belirtti." }),
        ["Sesli Çalışma"] = (new[] { "GRZ-360", "GRZ-080" }, new[] {
            "Dolum sırasında yüksek ıslık sesi geliyor.", "Rezervuar dolduktan sonra da su akış sesi devam ediyor.",
            "Gece saatlerinde rezervuar kendiliğinden doluyor." }),
        ["Yanlış Ürün Gönderimi"] = (new[] { "KPN-120", "GRZ-080", "KKP-210" }, new[] {
            "Siyah mat panel sipariş edildi, beyaz panel gönderildi.", "Slim model yerine standart rezervuar teslim edildi.",
            "Yavaş kapanan model yerine standart kapak geldi." }),
        ["Kurulum Kontrol Talebi"] = (new[] { "GRZ-360", "YSZ-150", "DKN-700" }, new[] {
            "Yeni binada toplu kurulum sonrası kontrol isteniyor.", "Usta kurulumunun yerinde kontrol edilmesini rica ediyoruz.",
            "Tadilat sonrası tüm ıslak hacimlerin kontrolü talep edildi." }),
    };

    public static readonly Dictionary<string, (string Teshis, string KargoKod, string ServisBilgi, string KargoBilgi, string Kapama)[]> Cozumler = new()
    {
        ["Sızıntı / Su Kaçağı"] = new[] {
            ("Conta Aşınması", "YDK-CNT-03", "Yerinde inceleme ve conta değişimi için servis yönlendirildi.", "Yedek conta seti kargoyla gönderildi.", "Conta yenilendi, sızıntı testi yapıldı ve sorun giderildi."),
            ("Hatalı Kurulum", "YDK-CNT-03", "Bağlantı noktalarının kontrolü için servis randevusu oluşturuldu.", "Montaj contası ve kılavuz gönderildi.", "Bağlantı yeniden yapıldı, sızdırmazlık sağlandı."),
            ("Kireçlenme", "YDK-BVN-02", "Ventil temizliği ve kontrol için servis yönlendirildi.", "Yedek boşaltma ventili gönderildi.", "Ventil değiştirildi, kireç önleme bilgisi verildi.") },
        ["Kırık / Hasarlı Ürün"] = new[] {
            ("Üretim Kaynaklı Çatlak", "YDK-MNT-04", "Hasar tespiti için servis yönlendirildi.", "Değişim için yeni menteşe takımı kargolandı.", "Ürün garanti kapsamında yenisiyle değiştirildi."),
            ("Kargo Hasarı", "YDK-MNT-04", "Hasar tespit tutanağı için servis yönlendirildi.", "Hasarlı parçanın yenisi kargoyla gönderildi.", "Kargo hasarı tutanakla belgelendi, yeni ürün teslim edildi."),
            ("Kullanım Hatası", "YDK-MNT-04", "Kullanım kontrolü için servis yönlendirildi.", "Ücretli yedek menteşe gönderildi.", "Kullanım kaynaklı kırılma; ücretli parça değişimi yapıldı.") },
        ["Eksik Parça"] = new[] {
            ("Eksik Parça Gönderimi", "YDK-CNT-03", "Eksik parça montajı için servis yönlendirildi.", "Eksik parça müşteriye kargoyla gönderildi.", "Eksik parça teslim edildi, müşteri bilgilendirildi.") },
        ["Montaj Sorunu"] = new[] {
            ("Hatalı Kurulum", "YDK-BSM-05", "Montaj kontrolü ve düzeltme için servis yönlendirildi.", "Montaj aparatı ve şablon gönderildi.", "Montaj servis tarafından düzeltildi, ürün çalışır durumda."),
            ("Sorun Tespit Edilmedi", "YDK-BSM-05", "Yerinde ölçüm için servis yönlendirildi.", "Montaj şablonu gönderildi.", "Ölçümler uygun; usta bilgilendirildi, montaj tamamlandı.") },
        ["Sesli Çalışma"] = new[] {
            ("Flotör Ayar Hatası", "YDK-FLT-01", "Flotör ayarı için teknik servis randevusu oluşturuldu.", "Yedek flotör seti kargoyla gönderildi.", "Flotör ayarlandı, dolum sesi normale döndü."),
            ("Kireçlenme", "YDK-FLT-01", "Flotör temizliği için servis yönlendirildi.", "Yedek flotör seti gönderildi.", "Flotör yenilendi, su kesme sorunu giderildi.") },
        ["Yanlış Ürün Gönderimi"] = new[] {
            ("Eksik Parça Gönderimi", "YDK-BSM-05", "Değişim teslimi için servis yönlendirildi.", "Doğru ürün kargoyla gönderildi, eski ürün iade alındı.", "Doğru ürün teslim edildi, yanlış ürün depoya iade edildi.") },
        ["Kurulum Kontrol Talebi"] = new[] {
            ("Sorun Tespit Edilmedi", "YDK-CNT-03", "Kurulum kontrolü için servis yönlendirildi.", "Bakım seti gönderildi.", "Kontrol tamamlandı, kurulum uygun bulundu."),
            ("Hatalı Kurulum", "YDK-CNT-03", "Kurulum kontrolü için servis yönlendirildi.", "Bakım seti gönderildi.", "Kurulumda eğim hatası düzeltildi, test edildi.") },
    };

    public static readonly Dictionary<string, string> IlServis = new()
    {
        ["İstanbul"] = TeknisyenServis, ["Kocaeli"] = TeknisyenServis, ["Ankara"] = "Ardıçlı Tesisat Servisi",
        ["Eskişehir"] = "Ardıçlı Tesisat Servisi", ["İzmir"] = "Sedefkent Teknik", ["Bursa"] = "Yeşilvadi Servis Noktası",
        ["Antalya"] = "Kumsallı Teknik Hizmetler", ["Adana"] = "Gümüşdere Tesisat",
    };
}
