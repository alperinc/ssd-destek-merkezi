namespace Orion_GKK_Api_Service.Dtos.GkkKayitDtos
{
    public class GetGkkKayitDto
    {
        public int gkk_id { get; set; }
        public int gkk_stokhareketid { get; set; }
        public int gkk_orneklesemsayisi { get; set; }
        public int gkk_stokhareketmiktar { get; set; }
        public DateTime gkk_kontroltarihi { get; set; }
        public string gkk_sonuc { get; set; }
        public string gkk_kontroleden { get; set; }
        public bool gkk_statu { get; set; }
        public DateTime gkk_islemtarihi { get; set; }

        public string sh_adi { get; set; }
        public string sh_kod { get; set; }
        public string sh_tedarikci { get; set; }
        public int sh_miktar { get; set; }
        
        
    }
}
