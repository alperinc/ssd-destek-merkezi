namespace Orion_GKK_Api_Service.Dtos.SsdIadeDtos
{
    public class GetSsdIadeDto
    {
        public int iade_id { get; set; }
        public string iade_servis { get; set; }
        public string iade_gelen { get; set; }
        public int iade_gelenadet { get; set; }
        public string iade_giden { get; set; }
        public int iade_gidenadet { get; set; }
        public DateTime iade_tarih { get; set; }
        public string iade_bilgi { get; set; }
    }
}
