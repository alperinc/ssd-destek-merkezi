using Orion_GKK_UI.Dtos.SsdBildirimDtos;
using Orion_GKK_UI.Dtos.SsdBildirimLogDtos;

namespace Orion_GKK_UI.ViewModels
{
    public class DashboardViewModel
    {
        public int SelectedYear { get; set; }
        public bool TumYillar { get; set; }

        // ---- Satır 1: Temel KPI ----
        public int ToplamBildirim { get; set; }
        public int AcikBildirim { get; set; }
        public int AksiyondaBildirim { get; set; }
        public int KapatildiBildirim { get; set; }
        public double AylikOrtBildirim { get; set; }

        // ---- Satır 2: Aksiyon KPI ----
        public int ToplamServis { get; set; }
        public int ToplamKargo { get; set; }
        public string EnCokKargoUrun { get; set; } = "—";
        public string EnCokServis { get; set; } = "—";
        public string EnSikSebep { get; set; } = "—";

        // ---- Chart: Aylık Trend (12 ay) ----
        public int[] AylikAdet { get; set; } = new int[12];

        // ---- Chart: Durum Dağılımı (doughnut) ----
        public List<string> DurumLabels { get; set; } = new();
        public List<int> DurumData { get; set; } = new();

        // ---- Chart: Top 5 Ürün (yatay bar) ----
        public List<string> UrunLabels { get; set; } = new();
        public List<int> UrunData { get; set; } = new();

        // ---- Chart: Sebep Dağılımı (pie) ----
        public List<string> SebepLabels { get; set; } = new();
        public List<int> SebepData { get; set; } = new();

        // ---- Tablolar ----
        public List<GetSsdBildirimDto> SonBildirimler { get; set; } = new();
        public List<GetSsdBildirimLogDto> SonLoglar { get; set; } = new();
    }
}
