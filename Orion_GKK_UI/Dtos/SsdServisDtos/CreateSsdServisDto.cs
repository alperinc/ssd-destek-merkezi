namespace Orion_GKK_UI.Dtos.SsdServisDtos
{
    public class CreateSsdServisDto
    {
        public int servis_id { get; set; }
        public string servis_adi { get; set; }
        public string servis_il { get; set; } // Added missing field
        public string servis_tel { get; set; }
        public string servis_bilgi { get; set; }
        public string servis_statu { get; set; }
        public string servis_bilgi2 { get; set; }
    }
}
