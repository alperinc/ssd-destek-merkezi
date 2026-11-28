using System.ComponentModel.DataAnnotations;

namespace Orion_GKK_Api_Service.Dtos.SsdTipDtos
{
    public class UpdateSsdTipDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir kayıt belirtilmelidir.")]
        public int tip_id { get; set; }
        [Required(ErrorMessage = "Bu alan zorunludur.")]
        [StringLength(100, ErrorMessage = "En fazla 100 karakter olabilir.")]
        public string tip_ad { get; set; }
        [StringLength(255, ErrorMessage = "En fazla 255 karakter olabilir.")]
        public string tip_acik { get; set; }
    }
}
