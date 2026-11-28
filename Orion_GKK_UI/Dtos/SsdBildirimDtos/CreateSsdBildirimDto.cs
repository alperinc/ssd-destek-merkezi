namespace Orion_GKK_UI.Dtos.SsdBildirimDtos
{
    public class CreateSsdBildirimDto
    {
        public int bil_sebep { get; set; }
        public int bil_urun { get; set; }
        public int bil_musteri { get; set; }
        public string bil_isim { get; set; }
        public int bil_durum { get; set; }
        public int? bil_yapitip { get; set; }
        public int? bil_aksiyon { get; set; }
        public int? bil_yonlendiren { get; set; }
        public string bil_aciklama { get; set; }
        public string bil_garanti { get; set; }
        public string? bil_kapamanotu { get; set; }
        public int bil_adet { get; set; }
        public DateTime bil_tarih { get; set; }
        public DateTime? bildirim_kaptarih { get; set; }
        public DateTime? bil_akstarih { get; set; }
    }
}
