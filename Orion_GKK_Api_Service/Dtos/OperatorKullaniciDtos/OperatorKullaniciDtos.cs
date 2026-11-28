namespace Orion_GKK_Api_Service.Dtos.OperatorKullaniciDtos
{
    /// <summary>Giriş doğrulama isteği.</summary>
    public class OperatorLoginDto
    {
        public string email { get; set; } = string.Empty;
        public string sifre { get; set; } = string.Empty;
    }

    /// <summary>Giriş başarılıysa dönen kullanıcı (hash DÖNMEZ).</summary>
    public class GetOperatorKullaniciDto
    {
        public int ok_id { get; set; }
        public string ok_email { get; set; } = string.Empty;
        public string ok_rol { get; set; } = "User";
        public string ok_dil { get; set; } = "tr";
    }

    /// <summary>Yönetim listesi satırı (hash DÖNMEZ).</summary>
    public class GetOperatorKullaniciYonetimDto
    {
        public int ok_id { get; set; }
        public string ok_email { get; set; } = string.Empty;
        public string ok_rol { get; set; } = "User";
        public string ok_dil { get; set; } = "tr";
        public bool ok_aktif { get; set; }
        public DateTime ok_olusturma { get; set; }
    }

    public class CreateOperatorKullaniciDto
    {
        public string ok_email { get; set; } = string.Empty;
        public string sifre { get; set; } = string.Empty;
        public string ok_rol { get; set; } = "User";
        public string ok_dil { get; set; } = "tr";
    }

    public class OperatorSifreDto
    {
        public int ok_id { get; set; }
        public string yeni_sifre { get; set; } = string.Empty;
    }

    public class OperatorRolDto
    {
        public int ok_id { get; set; }
        public string ok_rol { get; set; } = "User";
    }

    public class OperatorAktifDto
    {
        public int ok_id { get; set; }
        public bool ok_aktif { get; set; }
    }
}
