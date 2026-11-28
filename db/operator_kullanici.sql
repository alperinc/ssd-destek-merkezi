/* ============================================================
   ORION SSD - Operator Kullanicilari (Admin/User) DB tablosu
   Onceden appsettings.json "AppUsers" bolumundeydi; artik DB'de.
   Calistirmadan once dogru veritabanini sectiginden emin ol:
   lokal test:  OrionSSD_Test
   canli:       OrionSSD
   Mevcut tablolara DOKUNULMAZ; yalnizca 1 yeni tablo olusturur.
   Bilinen sifreli varsayilan hesap OLUSTURULMAZ. Ilk yonetici hesabini
   API uzerinden ekleyin (sifre API tarafinda hash'lenir):
     POST /api/OperatorKullanici  (X-Api-Key basligi ile)
     { "ok_email": "...", "sifre": "<guclu sifre>", "ok_rol": "Admin", "ok_dil": "tr" }
   ============================================================ */

IF OBJECT_ID('dbo.SSD_OPERATOR_KULLANICI', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SSD_OPERATOR_KULLANICI (
        ok_id          INT IDENTITY(1,1) PRIMARY KEY,
        ok_email       NVARCHAR(150)  NOT NULL UNIQUE,
        ok_sifre_hash  NVARCHAR(200)  NOT NULL,           -- PBKDF2: v1|iter|salt|hash
        ok_rol         NVARCHAR(20)   NOT NULL DEFAULT 'User',   -- 'Admin' | 'User'
        ok_dil         NVARCHAR(5)    NOT NULL DEFAULT 'tr',     -- tr/en/ru/ar
        ok_aktif       BIT            NOT NULL DEFAULT 1,
        ok_olusturma   DATETIME       NOT NULL DEFAULT GETDATE()
    );
END
GO

