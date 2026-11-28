using System.ComponentModel.DataAnnotations;

namespace Orion_GKK_Api_Service.Dtos.SsdUrunDtos
{
    public class CreateSsdUrunDto
    {
        [Required(ErrorMessage = "Bu alan zorunludur.")]
        [StringLength(400, ErrorMessage = "En fazla 400 karakter olabilir.")]
        public string urun_ad { get; set; }
        [StringLength(50, ErrorMessage = "En fazla 50 karakter olabilir.")]
        public string urun_kod { get; set; }
    }
}
