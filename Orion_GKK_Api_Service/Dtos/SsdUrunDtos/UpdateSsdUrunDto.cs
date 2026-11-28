using System.ComponentModel.DataAnnotations;

namespace Orion_GKK_Api_Service.Dtos.SsdUrunDtos
{
    public class UpdateSsdUrunDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir kayıt belirtilmelidir.")]
        public int urun_id { get; set; }
        [Required(ErrorMessage = "Bu alan zorunludur.")]
        [StringLength(400, ErrorMessage = "En fazla 400 karakter olabilir.")]
        public string urun_ad { get; set; }
        [StringLength(50, ErrorMessage = "En fazla 50 karakter olabilir.")]
        public string urun_kod { get; set; }
    }
}
