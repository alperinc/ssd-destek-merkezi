namespace Orion_GKK_Api_Service.Dtos.SsdBildirimDtos
{
    public class GetSsdBildirimRaporDto
    {
        public int bildirim_id { get; set; }
        public string bildirim_adi { get; set; }
        public DateTime bildirim_tarihi { get; set; }
        public string asama { get; set; }
        public string urun_adi { get; set; }
        public string urun_adi_tr { get; set; }
        public string sebep { get; set; }
        public string sebep_tr { get; set; }
        public string musteri_bildirimi { get; set; }
        public string musteri { get; set; }
        public string bolge { get; set; }
        public int urun_adet { get; set; }
        public string ssd_aciklamasi { get; set; }
        public string aksiyon_plani { get; set; }
        // SQL sorgusunda aksiyon_tarihi FORMAT ile string olarak döndürülüyor
        public string aksiyon_tarihi { get; set; }
        public string servis { get; set; }
        public string kargo { get; set; }
        public int adet { get; set; }
        public string yapi_tipi { get; set; }
        public string yapi_tipi_tr { get; set; }
        public string kayit_ilgilisi { get; set; }
        public string garanti { get; set; }
        public string kapama_notu { get; set; }
        public DateTime? kapama_tarihi { get; set; }
        public string teshis { get; set; }
        public string teshis_tr { get; set; }
        public DateTime? uretim_tarihi { get; set; }
    }
}
