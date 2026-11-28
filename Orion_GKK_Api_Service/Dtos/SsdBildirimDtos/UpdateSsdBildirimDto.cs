using System.ComponentModel.DataAnnotations;

namespace Orion_GKK_Api_Service.Dtos.SsdBildirimDtos
{
    public class UpdateSsdBildirimDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir kayıt belirtilmelidir.")]
        public int bil_id { get; set; }
        public int bil_sebep { get; set; }
        public int bil_urun { get; set; }
        public int bil_musteri { get; set; }
        [Required(ErrorMessage = "Bu alan zorunludur.")]
        [StringLength(255, ErrorMessage = "En fazla 255 karakter olabilir.")]
        public string bil_isim { get; set; }
        public int bil_durum { get; set; }
        public int? bil_yapitip { get; set; }
        public int? bil_aksiyon { get; set; }
        public int? bil_yonlendiren { get; set; }
        [StringLength(1255, ErrorMessage = "En fazla 1255 karakter olabilir.")]
        public string bil_aciklama { get; set; }
        [StringLength(5, ErrorMessage = "En fazla 5 karakter olabilir.")]
        public string bil_garanti { get; set; }
        [StringLength(1355, ErrorMessage = "En fazla 1355 karakter olabilir.")]
        public string? bil_kapamanotu { get; set; }
        public int bil_adet { get; set; }
        public DateTime bil_tarih { get; set; }
        public DateTime? bildirim_kaptarih { get; set; }
        public DateTime? bil_akstarih { get; set; }
        public int? bil_teshis_id { get; set; }
    }
}
