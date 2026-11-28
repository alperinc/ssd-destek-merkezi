using System.ComponentModel.DataAnnotations;

namespace Orion_GKK_Api_Service.Dtos.SsdIadeDtos
{
    public class UpdateSsdIadeDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir kayıt belirtilmelidir.")]
        public int iade_id { get; set; }
        [StringLength(55, ErrorMessage = "En fazla 55 karakter olabilir.")]
        public string iade_servis { get; set; }
        [StringLength(255, ErrorMessage = "En fazla 255 karakter olabilir.")]
        public string iade_gelen { get; set; }
        public int iade_gelenadet { get; set; }
        [StringLength(255, ErrorMessage = "En fazla 255 karakter olabilir.")]
        public string iade_giden { get; set; }
        public int iade_gidenadet { get; set; }
        public DateTime iade_tarih { get; set; }
        [StringLength(555, ErrorMessage = "En fazla 555 karakter olabilir.")]
        public string iade_bilgi { get; set; }
    }
}
