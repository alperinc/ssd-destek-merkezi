/* ============================================================
   ORION SSD - Servis Portali Tablolari
   Calistirmadan once dogru veritabanini sectiginden emin ol:
   lokal test:  OrionSSD_Test
   canli:       OrionSSD
   Mevcut tablolara DOKUNULMAZ; yalnizca 3 yeni tablo olusturur.
   ============================================================ */

-- 1) Teknik servis kullanicilari (mobil portal girisi)
IF OBJECT_ID('dbo.SSD_SERVIS_KULLANICI', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SSD_SERVIS_KULLANICI (
        sk_id          INT IDENTITY(1,1) PRIMARY KEY,
        sk_servis_id   INT            NOT NULL,           -- FK -> SSD_SERVIS.servis_id
        sk_ad          NVARCHAR(100)  NOT NULL,           -- kullanicinin adi soyadi
        sk_email       NVARCHAR(100)  NOT NULL UNIQUE,
        sk_sifre_hash  NVARCHAR(200)  NOT NULL,           -- PBKDF2: v1|iter|salt|hash
        sk_aktif       BIT            NOT NULL DEFAULT 1,
        sk_olusturma   DATETIME       NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_SK_SERVIS FOREIGN KEY (sk_servis_id)
            REFERENCES dbo.SSD_SERVIS (servis_id)
    );
END
GO

-- 2) Teknik servis hizmet formu (kagit formun birebir dijitali)
IF OBJECT_ID('dbo.SSD_SERVIS_FORM', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SSD_SERVIS_FORM (
        sf_id                INT IDENTITY(1,1) PRIMARY KEY,
        sf_no                NVARCHAR(20)   NULL,          -- SF-2026-0001 (otomatik)
        sf_aksiyon_id        INT            NOT NULL,      -- FK -> SSD_AKSIYON.aks_id
        sf_bildirim_id       INT            NOT NULL,      -- FK -> SSD_BILDIRIM.bil_id
        sf_servis_id         INT            NOT NULL,      -- FK -> SSD_SERVIS.servis_id
        sf_kullanici_id      INT            NULL,          -- formu dolduran (SSD_SERVIS_KULLANICI.sk_id)
        sf_tarih             DATETIME       NOT NULL DEFAULT GETDATE(),

        -- Musteri bilgileri (bildirimden on dolu, sahada duzeltilebilir)
        sf_musteri_adsoyad   NVARCHAR(150)  NULL,
        sf_musteri_tel       NVARCHAR(30)   NULL,
        sf_musteri_adres     NVARCHAR(300)  NULL,

        -- Urun bilgisi
        sf_urun_model        NVARCHAR(150)  NULL,
        sf_satinalma_tarih   NVARCHAR(50)   NULL,          -- "Satin alindigi/kuruldugu tarih" (yaklasik girilebilsin diye metin)

        sf_musteri_sikayeti  NVARCHAR(1000) NULL,
        sf_ariza_aciklamasi  NVARCHAR(1000) NULL,

        sf_garanti_kapsaminda BIT           NULL,          -- 1=kapsaminda, 0=degil
        sf_hata_sebebi       TINYINT        NULL,          -- 1=Kurulum 2=Kullanici 3=Yipranma-Eskime 4=Uretim

        sf_yapilan_hizmet    NVARCHAR(1000) NULL,
        sf_yapilan_km        DECIMAL(8,1)   NULL,
        sf_hizmet_tutari     DECIMAL(10,2)  NULL,

        sf_sonuc_giderildi   BIT            NULL,          -- 1=Sikayet giderildi, 0=giderilemedi
        sf_sonuc_aciklama    NVARCHAR(500)  NULL,

        -- Imzalar (PNG dosya yolu)
        sf_ts_imza_yolu      NVARCHAR(260)  NULL,          -- teknik servis imzasi
        sf_musteri_imza_yolu NVARCHAR(260)  NULL,
        sf_ssd_imza_yolu     NVARCHAR(260)  NULL,          -- satis sonrasi destek birimi (operator)

        -- "Bu kisim uretici firma tarafindan doldurulacaktir" (operator dashboard'dan)
        sf_ucret_alindi      BIT            NULL,
        sf_servis_memnun     BIT            NULL,
        sf_urun_memnun       BIT            NULL,
        sf_tavsiye_eder      BIT            NULL,

        sf_olusturma         DATETIME       NOT NULL DEFAULT GETDATE(),

        CONSTRAINT FK_SF_AKSIYON  FOREIGN KEY (sf_aksiyon_id)  REFERENCES dbo.SSD_AKSIYON  (aks_id),
        CONSTRAINT FK_SF_BILDIRIM FOREIGN KEY (sf_bildirim_id) REFERENCES dbo.SSD_BILDIRIM (bil_id),
        CONSTRAINT FK_SF_SERVIS   FOREIGN KEY (sf_servis_id)   REFERENCES dbo.SSD_SERVIS   (servis_id)
    );
END
GO

-- 3) Form fotograflari (bir forma birden cok resim)
IF OBJECT_ID('dbo.SSD_FORM_RESIM', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SSD_FORM_RESIM (
        fr_id      INT IDENTITY(1,1) PRIMARY KEY,
        fr_form_id INT           NOT NULL,
        fr_yol     NVARCHAR(260) NOT NULL,
        fr_tarih   DATETIME      NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_FR_FORM FOREIGN KEY (fr_form_id)
            REFERENCES dbo.SSD_SERVIS_FORM (sf_id) ON DELETE CASCADE
    );
END
GO

/* ------------------------------------------------------------
   SERVIS KULLANICISI: bilinen sifreli ornek hesap OLUSTURULMAZ.
   Kullanicilari arayuzdeki "Servis Kullanicilari" ekranindan, guclu bir
   sifreyle ekleyin (sifre API tarafinda hash'lenir).
   ------------------------------------------------------------ */
