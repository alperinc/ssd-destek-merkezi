/* Orion SSD - demo view'ları.
   Kaynak veritabanındaki *_TR view'larında sabit kodlanmış ürün/teşhis adları vardı;
   demoda tanım tabloları zaten Türkçe olduğu için view'lar doğrudan tablodan okur.
   Kullanılmayan ve başka bir veritabanına bağlı vw_SSD_Bildirim demoya alınmadı. */
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
CREATE VIEW [dbo].[TESHIS_TR] AS
SELECT s.teshis_id,
       COALESCE(s.teshis_ad, N'Bilinmeyen Teşhis') AS teshis_ad_tr,
       s.teshis_ad AS teshis_ad_ar
FROM dbo.SSD_TESHIS s;
GO
CREATE VIEW [dbo].[YAPI_TR] AS
SELECT s.yapi_id,
       COALESCE(s.yapi_ad, N'Bilinmeyen Yapı') AS yapi_ad_tr,
       s.yapi_ad AS yapi_ad_ar
FROM dbo.SSD_YAPITIP s;
GO
CREATE VIEW [dbo].[URUN_TR] AS
SELECT s.urun_id,
       COALESCE(s.urun_ad, N'Bilinmeyen Ürün') AS urun_ad_tr,
       s.urun_ad AS urun_ad_ar,
       s.urun_kod
FROM dbo.SSD_URUN s;
GO
CREATE VIEW [dbo].[SSD_RAPOR] AS
WITH CTE_AKSIYON AS (
    SELECT *,
           ROW_NUMBER() OVER (PARTITION BY bil_id ORDER BY aks_tarih DESC) AS rn
    FROM dbo.SSD_AKSIYON
)
SELECT
    b.bil_id                 AS bildirim_id,
    b.bil_isim               AS bildirim_adi,
    b.bil_tarih              AS bildirim_tarihi,
    d.durum_ad               AS asama,
    u.urun_ad                AS urun_adi,
    ut.urun_ad_tr            AS urun_adi_tr,
    t.tip_ad                 AS sebep,
    t.tip_acik               AS sebep_tr,
    b.bil_aciklama           AS musteri_bildirimi,
    m.mus_isim               AS musteri,
    m.mus_il                 AS bolge,
    b.bil_adet               AS urun_adet,
    a.aks_bilgi              AS ssd_aciklamasi,
    sc.secim_ad              AS aksiyon_plani,
    FORMAT(a.aks_tarih, 'dd.MM.yyyy HH:mm')  AS aksiyon_tarihi,
    CASE WHEN a.aks_secim = '2' THEN NULL ELSE sv.servis_adi END AS servis,
    CASE WHEN a.aks_secim = '1' THEN NULL
         ELSE CONCAT(au.urun_ad, CASE WHEN au.urun_kod IS NOT NULL THEN ' - ' + au.urun_kod ELSE '' END)
    END                      AS kargo,
    CASE WHEN a.aks_secim = '1' THEN 0 ELSE ISNULL(a.aks_adet, 0) END AS adet,
    y.yapi_ad                AS yapi_tipi,
    yt.yapi_ad_tr            AS yapi_tipi_tr,
    yo.yon_cari              AS kayit_ilgilisi,
    b.bil_garanti            AS garanti,
    b.bil_kapamanotu         AS kapama_notu,
    b.bildirim_kaptarih      AS kapama_tarihi,
    ts.teshis_ad             AS teshis,
    tst.teshis_ad_tr         AS teshis_tr,
    b.bil_akstarih           AS uretim_tarihi
FROM dbo.SSD_BILDIRIM b
LEFT JOIN dbo.SSD_MUSTERI      m   ON b.bil_musteri    = m.mus_id
LEFT JOIN dbo.SSD_URUN         u   ON b.bil_urun       = u.urun_id
LEFT JOIN dbo.URUN_TR          ut  ON b.bil_urun       = ut.urun_id
LEFT JOIN dbo.SSD_DURUM        d   ON b.bil_durum      = d.durum_id
LEFT JOIN dbo.SSD_TIP          t   ON b.bil_sebep      = t.tip_id
LEFT JOIN dbo.SSD_TESHIS       ts  ON b.bil_teshis_id  = ts.teshis_id
LEFT JOIN dbo.TESHIS_TR        tst ON b.bil_teshis_id  = tst.teshis_id
LEFT JOIN dbo.SSD_YAPITIP      y   ON b.bil_yapitip    = y.yapi_id
LEFT JOIN dbo.YAPI_TR          yt  ON b.bil_yapitip    = yt.yapi_id
LEFT JOIN dbo.SSD_YONLENDIREN  yo  ON b.bil_yonlendiren = yo.yon_id
LEFT JOIN CTE_AKSIYON          a   ON a.bil_id         = b.bil_id AND a.rn = 1
LEFT JOIN dbo.SSD_SERVIS       sv  ON a.aks_servis_id  = sv.servis_id
LEFT JOIN dbo.SSD_URUN         au  ON a.aks_urun_id    = au.urun_id
LEFT JOIN dbo.SSD_SECIM        sc  ON TRY_CAST(a.aks_secim AS INT) = sc.secim_id;
GO
