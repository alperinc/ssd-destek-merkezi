using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Orion_GKK_UI.Dtos.SsdAksiyonDtos
{
    public class CreateSsdAksiyonDto : IValidatableObject
    {
        public CreateSsdAksiyonDto()
        {
            aks_adet = 1;
            aks_tarih = DateTime.Now;
            aks_secim = "";
        }

        public int bil_id { get; set; }
        public int? aks_servis_id { get; set; }
        public int? aks_personel_id { get; set; }
        public int? aks_urun_id { get; set; }
        public int? aks_adet { get; set; }
        public string? aks_bilgi { get; set; }
        public string? aks_durum { get; set; }

        [Required(ErrorMessage = "Seçim alanı gereklidir.")]
        public string? aks_secim { get; set; }

        public DateTime? aks_tarih { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (aks_personel_id == null)
            {
                yield return new ValidationResult("İlgili Kişi alanı gereklidir.", new[] { nameof(aks_personel_id) });
            }
            if (aks_secim == "1")
            {
                if (aks_servis_id == null)
                {
                    yield return new ValidationResult("Servis alanı gereklidir.", new[] { nameof(aks_servis_id) });
                }
            }
            else if (aks_secim == "2")
            {
                if (aks_urun_id == null)
                {
                    yield return new ValidationResult("Kargo/Ürün alanı gereklidir.", new[] { nameof(aks_urun_id) });
                }
                if (!aks_adet.HasValue)
                {
                    yield return new ValidationResult("Adet alanı gereklidir.", new[] { nameof(aks_adet) });
                }
            }
        }
    }
}
