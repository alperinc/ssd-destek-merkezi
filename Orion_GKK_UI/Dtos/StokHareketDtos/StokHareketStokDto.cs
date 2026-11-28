namespace Orion_GKK_UI.Dtos.StokHareketDtos
{
    //public class StokHareketStokDto
    //{

    //    public int sh_id { get; set; }
    //    public string s_adi { get; set; }
    //    public string s_kod { get; set; }
    //    public int sh_miktar { get; set; }
    //    public DateTime sh_tarih { get; set; }
    //    public string sh_tedarikci { get; set; }

    //    public string DropdownText => $"{s_adi} - {sh_tedarikci} - {s_kod} - {sh_tarih}";
    //}
    public class StokHareketStokDto
    {
        public int sh_id { get; set; }
        public string s_adi { get; set; }
        public string s_kod { get; set; }
        public int sh_miktar { get; set; }
        public DateTime sh_tarih { get; set; }
        public string sh_tedarikci { get; set; } // Yeni eklenen alan

        public string DropdownText
        {
            get
            {
                string tedarikciShort = string.IsNullOrEmpty(sh_tedarikci) ? string.Empty : sh_tedarikci.Substring(0, Math.Min(11, sh_tedarikci.Length));
                return $"{s_adi} - {tedarikciShort} - {s_kod} - {sh_tarih.ToString("yyyy-MM-dd")}";
            }
        }
    }

}
