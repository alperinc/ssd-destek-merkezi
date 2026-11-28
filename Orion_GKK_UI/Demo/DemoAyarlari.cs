namespace Orion_GKK_UI.Demo
{
    /// <summary>
    /// "Demo" yapılandırma bölümü. Enabled=false iken uygulamanın davranışı değişmez.
    /// Hesap şifreleri asla appsettings dosyalarında tutulmaz; sunucuda ortam değişkeniyle verilir:
    ///   Demo__Hesaplar__Yonetici__Sifre, Demo__Hesaplar__Calisan__Sifre, Demo__Hesaplar__Izleyici__Sifre
    /// </summary>
    public class DemoAyarlari
    {
        public bool Enabled { get; set; }

        /// <summary>Yalnızca demo verisi hazırlanırken açılır; engeller devre dışı kalır.</summary>
        public bool HazirlikModu { get; set; }

        /// <summary>Doluysa (ör. "Yonetici") ziyaretçi giriş ekranı yerine bu hesapla doğrudan panele alınır.</summary>
        public string? OtomatikGirisRolu { get; set; }

        /// <summary>Anahtar: Yonetici / Calisan / Izleyici</summary>
        public Dictionary<string, DemoHesap> Hesaplar { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    }

    public class DemoHesap
    {
        public string Email { get; set; } = string.Empty;
        public string Sifre { get; set; } = string.Empty;
    }

    public static class Roller
    {
        public const string Admin = "Admin";
        public const string User = "User";
        public const string Izleyici = "Izleyici";
        public const string Servis = "Servis";

        /// <summary>Operatör panelini görebilen roller.</summary>
        public static readonly string[] Operator = { Admin, User, Izleyici };

        public static string Ad(string? rol) => rol switch
        {
            Admin => "Yönetici",
            User => "Çalışan",
            Izleyici => "İzleyici",
            _ => rol ?? ""
        };
    }
}
