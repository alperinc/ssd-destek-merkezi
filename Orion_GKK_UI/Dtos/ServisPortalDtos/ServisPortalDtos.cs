namespace Orion_GKK_UI.Dtos.ServisPortalDtos
{
    public class GetServisKullaniciDto
    {
        public int sk_id { get; set; }
        public int sk_servis_id { get; set; }
        public string sk_ad { get; set; } = string.Empty;
        public string sk_email { get; set; } = string.Empty;
        public string servis_adi { get; set; } = string.Empty;
    }

    public class GetServisIsDto
    {
        public int aks_id { get; set; }
        public int bil_id { get; set; }
        public string? bil_isim { get; set; }
        public string? bil_aciklama { get; set; }
        public string? mus_isim { get; set; }
        public string? mus_tel { get; set; }
        public string? mus_il { get; set; }
        public string? mus_ilce { get; set; }
        public string? mus_adres { get; set; }
        public string? urun_ad { get; set; }
        public string? urun_kod { get; set; }
        public int aks_adet { get; set; }
        public string? aks_bilgi { get; set; }
        public string? aks_durum { get; set; }
        public DateTime? aks_tarih { get; set; }
        public int? sf_id { get; set; }
    }

    public class CreateServisFormDto
    {
        public int sf_aksiyon_id { get; set; }
        public int sf_bildirim_id { get; set; }
        public int sf_servis_id { get; set; }
        public int? sf_kullanici_id { get; set; }
        public string? sf_musteri_adsoyad { get; set; }
        public string? sf_musteri_tel { get; set; }
        public string? sf_musteri_adres { get; set; }
        public string? sf_urun_model { get; set; }
        public string? sf_satinalma_tarih { get; set; }
        public string? sf_musteri_sikayeti { get; set; }
        public string? sf_ariza_aciklamasi { get; set; }
        public bool? sf_garanti_kapsaminda { get; set; }
        public byte? sf_hata_sebebi { get; set; }
        public string? sf_yapilan_hizmet { get; set; }
        public decimal? sf_yapilan_km { get; set; }
        public decimal? sf_hizmet_tutari { get; set; }
        public bool? sf_sonuc_giderildi { get; set; }
        public string? sf_sonuc_aciklama { get; set; }
        public string? ts_imza_base64 { get; set; }
        public string? musteri_imza_base64 { get; set; }
    }

    public class GetServisFormDto
    {
        public int sf_id { get; set; }
        public string? sf_no { get; set; }
        public int sf_aksiyon_id { get; set; }
        public int sf_bildirim_id { get; set; }
        public int sf_servis_id { get; set; }
        public int? sf_kullanici_id { get; set; }
        public DateTime sf_tarih { get; set; }
        public string? sf_musteri_adsoyad { get; set; }
        public string? sf_musteri_tel { get; set; }
        public string? sf_musteri_adres { get; set; }
        public string? sf_urun_model { get; set; }
        public string? sf_satinalma_tarih { get; set; }
        public string? sf_musteri_sikayeti { get; set; }
        public string? sf_ariza_aciklamasi { get; set; }
        public bool? sf_garanti_kapsaminda { get; set; }
        public byte? sf_hata_sebebi { get; set; }
        public string? sf_yapilan_hizmet { get; set; }
        public decimal? sf_yapilan_km { get; set; }
        public decimal? sf_hizmet_tutari { get; set; }
        public bool? sf_sonuc_giderildi { get; set; }
        public string? sf_sonuc_aciklama { get; set; }
        public string? sf_ts_imza_yolu { get; set; }
        public string? sf_musteri_imza_yolu { get; set; }
        public string? sf_ssd_imza_yolu { get; set; }
        public bool? sf_ucret_alindi { get; set; }
        public bool? sf_servis_memnun { get; set; }
        public bool? sf_urun_memnun { get; set; }
        public bool? sf_tavsiye_eder { get; set; }
        public DateTime sf_olusturma { get; set; }
        public string? servis_adi { get; set; }
        public string? bil_isim { get; set; }
        public string? sk_ad { get; set; }
    }

    public class GetFormResimDto
    {
        public int fr_id { get; set; }
        public int fr_form_id { get; set; }
        public string fr_yol { get; set; } = string.Empty;
        public DateTime fr_tarih { get; set; }
    }

    public class GetFormTakipDto
    {
        public int sf_id { get; set; }
        public string? sf_no { get; set; }
        public DateTime sf_tarih { get; set; }
        public string? bil_isim { get; set; }
        public string? servis_adi { get; set; }
        public string? sf_musteri_adsoyad { get; set; }
        public bool? sf_sonuc_giderildi { get; set; }
        public bool? sf_garanti_kapsaminda { get; set; }
        public int resim_sayisi { get; set; }
        public bool anket_dolu { get; set; }
    }

    public class FormDetayViewModel
    {
        public GetServisFormDto form { get; set; } = new();
        public List<GetFormResimDto> resimler { get; set; } = new();
    }

    public class GetServisKullaniciYonetimDto
    {
        public int sk_id { get; set; }
        public int sk_servis_id { get; set; }
        public string? servis_adi { get; set; }
        public string sk_ad { get; set; } = string.Empty;
        public string sk_email { get; set; } = string.Empty;
        public bool sk_aktif { get; set; }
        public DateTime sk_olusturma { get; set; }
    }
}
