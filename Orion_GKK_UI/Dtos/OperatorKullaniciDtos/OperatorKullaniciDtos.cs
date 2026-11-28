namespace Orion_GKK_UI.Dtos.OperatorKullaniciDtos
{
    /// <summary>API /login yanıtı (hash içermez).</summary>
    public class GetOperatorKullaniciDto
    {
        public int ok_id { get; set; }
        public string ok_email { get; set; } = string.Empty;
        public string ok_rol { get; set; } = "User";
        public string ok_dil { get; set; } = "tr";
    }

    /// <summary>Yönetim listesi satırı.</summary>
    public class GetOperatorKullaniciYonetimDto
    {
        public int ok_id { get; set; }
        public string ok_email { get; set; } = string.Empty;
        public string ok_rol { get; set; } = "User";
        public string ok_dil { get; set; } = "tr";
        public bool ok_aktif { get; set; }
        public DateTime ok_olusturma { get; set; }
    }
}
