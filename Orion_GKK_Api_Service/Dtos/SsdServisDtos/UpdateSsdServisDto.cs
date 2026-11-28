using System.ComponentModel.DataAnnotations;

namespace Orion_GKK_Api_Service.Dtos.SsdServisDtos
{
    public class UpdateSsdServisDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir kayıt belirtilmelidir.")]
        public int servis_id { get; set; }
        [Required(ErrorMessage = "Bu alan zorunludur.")]
        [StringLength(100, ErrorMessage = "En fazla 100 karakter olabilir.")]
        public string servis_adi { get; set; }
        [StringLength(100, ErrorMessage = "En fazla 100 karakter olabilir.")]
        public string servis_il { get; set; }
        [StringLength(20, ErrorMessage = "En fazla 20 karakter olabilir.")]
        public string servis_tel { get; set; }
        [StringLength(455, ErrorMessage = "En fazla 455 karakter olabilir.")]
        public string servis_bilgi { get; set; }
        [StringLength(50, ErrorMessage = "En fazla 50 karakter olabilir.")]
        public string servis_statu { get; set; }
        [StringLength(655, ErrorMessage = "En fazla 655 karakter olabilir.")]
        public string servis_bilgi2 { get; set; }
    }
}
