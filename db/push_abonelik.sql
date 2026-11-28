/* ============================================================
   ORION SSD - Web Push abonelik tablosu (Faz 2)
   Lokal: OrionSSD_Test  |  Canli: OrionSSD
   Mevcut tablolara DOKUNULMAZ.
   ============================================================ */

IF OBJECT_ID('dbo.SSD_PUSH_ABONELIK', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SSD_PUSH_ABONELIK (
        pa_id          INT IDENTITY(1,1) PRIMARY KEY,
        pa_kullanici_id INT            NOT NULL,         -- FK -> SSD_SERVIS_KULLANICI.sk_id
        pa_endpoint    NVARCHAR(500)  NOT NULL,          -- push servis endpoint URL'i
        pa_p256dh      NVARCHAR(200)  NOT NULL,          -- istemci public key
        pa_auth        NVARCHAR(100)  NOT NULL,          -- auth secret
        pa_olusturma   DATETIME       NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_PA_KULLANICI FOREIGN KEY (pa_kullanici_id)
            REFERENCES dbo.SSD_SERVIS_KULLANICI (sk_id) ON DELETE CASCADE
    );

    -- Aynı endpoint'in tekrar kaydını hızlı bulmak/engellemek için
    CREATE INDEX IX_PA_ENDPOINT ON dbo.SSD_PUSH_ABONELIK (pa_endpoint);
    CREATE INDEX IX_PA_KULLANICI ON dbo.SSD_PUSH_ABONELIK (pa_kullanici_id);
END
GO
