using System.ComponentModel.DataAnnotations;

namespace Orion_GKK_Api_Service.Dtos.SsdTeshisDtos
{
    public class UpdateSsdTeshisDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir kayıt belirtilmelidir.")]
        public int teshis_id { get; set; }
        [Required(ErrorMessage = "Bu alan zorunludur.")]
        [StringLength(100, ErrorMessage = "En fazla 100 karakter olabilir.")]
        public string teshis_ad { get; set; }
    }
}
