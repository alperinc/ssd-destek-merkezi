using Orion_GKK_UI.Dtos.SsdBildirimDtos;

namespace Orion_GKK_UI.ViewModels
{
    /// <summary>
    /// Bildirim Index sayfası: aktif kuyruklar (Yeni, İşlemde) tam yüklenir,
    /// Çözülenler listesi sayfalı + sunucu taraflı aramalı gelir.
    /// </summary>
    public class SsdBildirimIndexViewModel
    {
        public List<GetSsdBildirimDto> Yeni { get; set; } = new();
        public List<GetSsdBildirimDto> Islemde { get; set; } = new();
        public List<GetSsdBildirimDto> Cozulenler { get; set; } = new();

        public int CozulenToplam { get; set; }
        public int Sayfa { get; set; } = 1;
        public int SayfaBoyutu { get; set; } = 50;
        public string? Arama { get; set; }

        public int ToplamSayfa => SayfaBoyutu > 0
            ? (int)Math.Ceiling((double)CozulenToplam / SayfaBoyutu)
            : 1;
    }

    /// <summary>API'nin sayfalı yanıtını karşılamak için</summary>
    public class PagedBildirimResult
    {
        public List<GetSsdBildirimDto> items { get; set; } = new();
        public int total { get; set; }
        public int page { get; set; }
        public int pageSize { get; set; }
    }
}
