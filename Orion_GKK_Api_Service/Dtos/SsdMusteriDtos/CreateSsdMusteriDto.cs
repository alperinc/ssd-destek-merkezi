using System.ComponentModel.DataAnnotations;

namespace Orion_GKK_Api_Service.Dtos.SsdMusteriDtos
{
    public class CreateSsdMusteriDto
    {
        [Required(ErrorMessage = "Bu alan zorunludur.")]
        [StringLength(100, ErrorMessage = "En fazla 100 karakter olabilir.")]
        public string mus_isim { get; set; }
        [StringLength(20, ErrorMessage = "En fazla 20 karakter olabilir.")]
        public string mus_tel { get; set; }
        [StringLength(50, ErrorMessage = "En fazla 50 karakter olabilir.")]
        public string mus_il { get; set; }
        [StringLength(50, ErrorMessage = "En fazla 50 karakter olabilir.")]
        public string mus_ilce { get; set; }
        [StringLength(255, ErrorMessage = "En fazla 255 karakter olabilir.")]
        public string mus_adres { get; set; }
    }
}
