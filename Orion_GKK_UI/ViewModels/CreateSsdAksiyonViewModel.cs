using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using Orion_GKK_UI.Dtos.SsdAksiyonDtos;

namespace Orion_GKK_UI.ViewModels
{
    public class CreateSsdAksiyonViewModel
    {
        [Required]
        public CreateSsdAksiyonDto Aksiyon { get; set; }

        public IEnumerable<SelectListItem> ServisListesi { get; set; }
        public IEnumerable<SelectListItem> KargoListesi { get; set; }
        public IEnumerable<SelectListItem> BildirimListesi { get; set; }
        public IEnumerable<SelectListItem> PersonelListesi { get; set; }
        public IEnumerable<SelectListItem> SecimListesi { get; set; }

        public CreateSsdAksiyonViewModel()
        {
            Aksiyon = new CreateSsdAksiyonDto();
            ServisListesi = new List<SelectListItem>();
            KargoListesi = new List<SelectListItem>();
            BildirimListesi = new List<SelectListItem>();
            PersonelListesi = new List<SelectListItem>();
            SecimListesi = new List<SelectListItem>();
        }
    }
}
