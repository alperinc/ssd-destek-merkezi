namespace Orion_GKK_UI.Dtos.IsemriDtos
{
    public class IsemriDto
    {
        public int isemri_id { get; set; }
        public string isemri_kodu { get; set; }
        public string isemri_adi { get; set; }
        public string isemri_mamul { get; set; }
        public DateTime isemri_tarih { get; set; }

        public string DropdownText
        {
            get
            {
                return $"{isemri_kodu} - {isemri_adi} - {isemri_tarih.ToString("yyyy-MM-dd")}";
            }
        }
    }
}
