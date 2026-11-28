using System.ComponentModel.DataAnnotations;

namespace Orion_GKK_Api_Service.Dtos.SsdTipDtos
{
    public class CreateSsdTipDto
    {

        [Required(ErrorMessage = "Bu alan zorunludur.")]
        [StringLength(100, ErrorMessage = "En fazla 100 karakter olabilir.")]
        public string tip_ad { get; set; }
        [StringLength(255, ErrorMessage = "En fazla 255 karakter olabilir.")]
        public string tip_acik { get; set; }
    }
}
