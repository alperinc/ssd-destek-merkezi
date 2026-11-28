namespace Orion_GKK_Api_Service.Dtos.KontrolFormuKayitDtos
{
    public class KontrolFormuKayitDto
    {
        public int kfk_id { get; set; }
        public int kfk_kfid { get; set; }
        public int kfk_ktid { get; set; }
        public string kfk_deger { get; set; }
        public int kfk_kabuladet { get; set; }
        public int kfk_redadet { get; set; }
        public string kfk_sonuc { get; set; }

        public string kt_tanim { get; set; }
        public string kt_aciklama { get; set; }
        public string kt_kabulkriteri { get; set; }
    }
}
