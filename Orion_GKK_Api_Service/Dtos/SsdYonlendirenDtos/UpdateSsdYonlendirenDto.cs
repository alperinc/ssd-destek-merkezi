using System.ComponentModel.DataAnnotations;

namespace Orion_GKK_Api_Service.Dtos.SsdYonlendirenDtos
{
    public class UpdateSsdYonlendirenDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir kayıt belirtilmelidir.")]
        public int yon_id { get; set; }
        [Required(ErrorMessage = "Bu alan zorunludur.")]
        [StringLength(100, ErrorMessage = "En fazla 100 karakter olabilir.")]
        public string yon_cari { get; set; }
        [StringLength(100, ErrorMessage = "En fazla 100 karakter olabilir.")]
        public string yon_kod { get; set; }
    }
}
