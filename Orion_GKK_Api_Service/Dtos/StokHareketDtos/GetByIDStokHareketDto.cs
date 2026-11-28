namespace Orion_GKK_Api_Service.Dtos.StokHareketDtos
{
    public class GetByIDStokHareketDto
    {
        public int sh_id { get; set; }
        public int sh_stokid { get; set; }
        public int sh_miktar { get; set; }
        public DateTime sh_tarih { get; set; }

        public string sh_tedarikci { get; set; }
    }
}
