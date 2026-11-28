/* Orion SSD - sabit kimlikli referans kayıtları.
   Uygulama kodu bu kimlikleri sabit kullanır (SsdBildirimController: durum 2/4/5,
   SsdAksiyonController: seçim 1=Servis, 2=Kargo). IDENTITY ile API'den eklenemedikleri
   için şemanın parçası olarak burada tutulur. Tekrar çalıştırılabilir. */
SET NOCOUNT ON;

SET IDENTITY_INSERT dbo.SSD_DURUM ON;
MERGE dbo.SSD_DURUM AS h
USING (VALUES (2, N'Yeni Bildirim'), (4, N'Aksiyonda'), (5, N'Çözüldü'), (7, N'Kalite Sürecinde'))
      AS k(durum_id, durum_ad)
ON h.durum_id = k.durum_id
WHEN NOT MATCHED THEN INSERT (durum_id, durum_ad) VALUES (k.durum_id, k.durum_ad);
SET IDENTITY_INSERT dbo.SSD_DURUM OFF;

SET IDENTITY_INSERT dbo.SSD_SECIM ON;
MERGE dbo.SSD_SECIM AS h
USING (VALUES (1, N'Servis'), (2, N'Kargo')) AS k(secim_id, secim_ad)
ON h.secim_id = k.secim_id
WHEN NOT MATCHED THEN INSERT (secim_id, secim_ad) VALUES (k.secim_id, k.secim_ad);
SET IDENTITY_INSERT dbo.SSD_SECIM OFF;
