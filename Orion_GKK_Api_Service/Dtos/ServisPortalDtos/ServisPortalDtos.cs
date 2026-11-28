namespace Orion_GKK_Api_Service.Dtos.ServisPortalDtos
{
    /// <summary>Mobil portal giriş isteği</summary>
    public class ServisLoginDto
    {
        public string email { get; set; } = string.Empty;
        public string sifre { get; set; } = string.Empty;
    }

    /// <summary>Giriş başarılıysa dönen kullanıcı bilgisi (hash asla dönmez)</summary>
    public class GetServisKullaniciDto
    {
        public int sk_id { get; set; }
        public int sk_servis_id { get; set; }
        public string sk_ad { get; set; } = string.Empty;
        public string sk_email { get; set; } = string.Empty;
        public string servis_adi { get; set; } = string.Empty;
    }

    /// <summary>Teknik servise atanmış iş (işlerim listesi + form ön doldurma)</summary>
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
        public int? sf_id { get; set; }   // form doldurulduysa form id'si
    }

    /// <summary>Teknik servis hizmet formu gönderimi (kağıt formun dijitali)</summary>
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
        public byte? sf_hata_sebebi { get; set; }   // 1=Kurulum 2=Kullanıcı 3=Yıpranma-Eskime 4=Üretim

        public string? sf_yapilan_hizmet { get; set; }
        public decimal? sf_yapilan_km { get; set; }
        public decimal? sf_hizmet_tutari { get; set; }

        public bool? sf_sonuc_giderildi { get; set; }
        public string? sf_sonuc_aciklama { get; set; }

        // İmzalar: canvas'tan gelen base64 PNG (data:image/png;base64,... veya salt base64)
        public string? ts_imza_base64 { get; set; }
        public string? musteri_imza_base64 { get; set; }
    }

    /// <summary>Form görüntüleme (mobil + operatör dashboard)</summary>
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

        // join alanları
        public string? servis_adi { get; set; }
        public string? bil_isim { get; set; }
        public string? sk_ad { get; set; }
    }

    /// <summary>Operatör takip listesi satırı</summary>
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

    /// <summary>Üretici firma anket bölümü (operatör doldurur)</summary>
    public class UpdateFormAnketDto
    {
        public int sf_id { get; set; }
        public bool? sf_ucret_alindi { get; set; }
        public bool? sf_servis_memnun { get; set; }
        public bool? sf_urun_memnun { get; set; }
        public bool? sf_tavsiye_eder { get; set; }
    }

    /// <summary>Form fotoğrafı</summary>
    public class GetFormResimDto
    {
        public int fr_id { get; set; }
        public int fr_form_id { get; set; }
        public string fr_yol { get; set; } = string.Empty;
        public DateTime fr_tarih { get; set; }
    }

    // ---------- Kullanıcı yönetimi (operatör/admin) ----------

    /// <summary>Yönetim listesi satırı</summary>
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

    /// <summary>Yeni servis kullanıcısı (şifre düz gelir, API hash'leyip saklar)</summary>
    public class CreateServisKullaniciDto
    {
        public int sk_servis_id { get; set; }
        public string sk_ad { get; set; } = string.Empty;
        public string sk_email { get; set; } = string.Empty;
        public string sifre { get; set; } = string.Empty;
    }

    public class SifreSifirlaDto
    {
        public int sk_id { get; set; }
        public string yeni_sifre { get; set; } = string.Empty;
    }

    public class AktifDegistirDto
    {
        public int sk_id { get; set; }
        public bool sk_aktif { get; set; }
    }

    // ---------- Web Push ----------

    /// <summary>Tarayıcıdan gelen push aboneliği</summary>
    public class PushAboneDto
    {
        public int sk_id { get; set; }
        public string endpoint { get; set; } = string.Empty;
        public string p256dh { get; set; } = string.Empty;
        public string auth { get; set; } = string.Empty;
    }

    public class PushAboneSilDto
    {
        public string endpoint { get; set; } = string.Empty;
    }

    /// <summary>Push gönderirken kullanılan abonelik kaydı</summary>
    public class PushAbonelikDto
    {
        public int pa_id { get; set; }
        public string pa_endpoint { get; set; } = string.Empty;
        public string pa_p256dh { get; set; } = string.Empty;
        public string pa_auth { get; set; } = string.Empty;
    }
}
