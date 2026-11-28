namespace Orion_GKK_Api_Service.Dtos.KontrolKayitDtos
{
    public class KontrolKayitDto
    {
        public int kk_id { get; set; }
        public int kk_gkkid { get; set; }
        public int kk_ktid { get; set; }
        public int kk_kabuladet { get; set; }
        public int kk_redadet { get; set; }
        public string kk_sonuc { get; set; }

        // Yeni eklenen alanlar
        public string kt_tanim { get; set; }
        public string kt_aciklama { get; set; }
        public string kt_kabulkriteri { get; set; }
    }
}
