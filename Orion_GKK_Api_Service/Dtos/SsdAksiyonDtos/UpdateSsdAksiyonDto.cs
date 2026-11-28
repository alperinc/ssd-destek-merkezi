using System.ComponentModel.DataAnnotations;

namespace Orion_GKK_Api_Service.Dtos.SsdAksiyonDtos
{
    public class UpdateSsdAksiyonDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir kayıt belirtilmelidir.")]
        public int aks_id { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir kayıt belirtilmelidir.")]
        public int bil_id { get; set; }
        public int? aks_servis_id { get; set; }
        public int? aks_personel_id { get; set; }
        public int? aks_urun_id { get; set; }
        public int aks_adet { get; set; }
        [StringLength(255, ErrorMessage = "En fazla 255 karakter olabilir.")]
        public string aks_bilgi { get; set; }
        [StringLength(100, ErrorMessage = "En fazla 100 karakter olabilir.")]
        public string aks_durum { get; set; }
        public DateTime? aks_tarih { get; set; }
        [StringLength(50, ErrorMessage = "En fazla 50 karakter olabilir.")]
        public string aks_secim { get; set; }
    }
}
