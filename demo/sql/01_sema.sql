/* Orion SSD - demo şeması (yalnızca yapı). Export-Schema.ps1 ile üretildi; elle düzenlemeyin. */
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
CREATE TABLE [dbo].[GKK_KAYIT](
	[gkk_id] [int] IDENTITY(1,1) NOT NULL,
	[gkk_stokhareketid] [int] NULL,
	[gkk_orneklesemsayisi] [int] NULL,
	[gkk_stokhareketmiktar] [int] NULL,
	[gkk_kontroltarihi] [datetime] NULL,
	[gkk_sonuc] [nvarchar](max) NULL,
	[gkk_kontroleden] [nvarchar](100) NULL,
	[gkk_statu] [bit] NULL,
	[gkk_islemtarihi] [datetime] NULL,
 CONSTRAINT [PK__GKK_KAYI__53F096D60B42BFFF] PRIMARY KEY CLUSTERED 
(
	[gkk_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UQ_GKK_STOKHAREKETID] UNIQUE NONCLUSTERED 
(
	[gkk_stokhareketid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
CREATE TABLE [dbo].[ISEMRI](
	[isemri_id] [int] IDENTITY(1,1) NOT NULL,
	[isemri_guid] [nvarchar](255) NULL,
	[isemri_kodu] [nvarchar](50) NULL,
	[isemri_mamul] [nvarchar](255) NULL,
	[isemri_adi] [nvarchar](255) NULL,
	[isemri_bant] [nvarchar](50) NULL,
	[isemri_tarih] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[isemri_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
CREATE TABLE [dbo].[KONTROL_FORMU](
	[kf_id] [int] IDENTITY(1400000,1) NOT NULL,
	[kf_tarih] [datetime] NULL,
	[kf_urunkodu] [nvarchar](150) NULL,
	[kf_urunadi] [nvarchar](250) NULL,
	[kf_musteri] [nvarchar](250) NULL,
	[kf_partiadedi] [int] NULL,
	[kf_isemrino] [int] NULL,
	[kf_kontroleden] [nvarchar](50) NULL,
	[kf_statü] [nvarchar](50) NULL,
	[kf_islemtarihi] [datetime] NULL,
	[kf_islemsonuc] [nvarchar](255) NULL,
PRIMARY KEY CLUSTERED 
(
	[kf_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
CREATE TABLE [dbo].[KONTROL_FORMU_KAYITLARI](
	[kfk_id] [int] IDENTITY(1,1) NOT NULL,
	[kfk_kfid] [int] NULL,
	[kfk_ktid] [int] NULL,
	[kfk_deger] [nvarchar](10) NULL,
	[kfk_kabuladet] [int] NULL,
	[kfk_redadet] [int] NULL,
	[kfk_sonuc] [nvarchar](50) NULL,
PRIMARY KEY CLUSTERED 
(
	[kfk_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
CREATE TABLE [dbo].[KONTROL_KAYITLARI](
	[kk_id] [int] IDENTITY(1,1) NOT NULL,
	[kk_gkkid] [int] NULL,
	[kk_ktid] [int] NULL,
	[kk_kabuladet] [int] NULL,
	[kk_redadet] [int] NULL,
	[kk_sonuc] [nvarchar](50) NULL,
 CONSTRAINT [PK__KONTROL___4EBC2F6699C55388] PRIMARY KEY CLUSTERED 
(
	[kk_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
CREATE TABLE [dbo].[KONTROL_RESIM](
	[ko_resimid] [int] IDENTITY(1,1) NOT NULL,
	[ko_resimyolu] [nvarchar](max) NULL,
	[ko_resimkt] [int] NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
CREATE TABLE [dbo].[KONTROL_TANIMLARI](
	[kt_id] [int] IDENTITY(1,1) NOT NULL,
	[kt_stokid] [int] NULL,
	[kt_tanim] [nvarchar](255) NULL,
	[kt_kabulkriteri] [nvarchar](255) NULL,
	[kt_sartliesik] [int] NULL,
	[kt_redesik] [int] NULL,
	[kt_tarih] [datetime] NULL,
	[kt_statu] [bit] NULL,
	[kt_foto1] [nvarchar](max) NULL,
	[kt_aciklama] [nvarchar](max) NULL,
 CONSTRAINT [PK__KONTROL___E9B8B8C980506053] PRIMARY KEY CLUSTERED 
(
	[kt_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
CREATE TABLE [dbo].[SSD_AKSIYON](
	[aks_id] [int] IDENTITY(1,1) NOT NULL,
	[aks_adet] [int] NULL,
	[aks_bilgi] [nvarchar](255) NULL,
	[aks_durum] [nvarchar](100) NULL,
	[aks_tarih] [datetime] NULL,
	[aks_secim] [nvarchar](50) NULL,
	[bil_id] [int] NULL,
	[aks_servis_id] [int] NULL,
	[aks_personel_id] [int] NULL,
	[aks_urun_id] [int] NULL,
 CONSTRAINT [PK__SSD_AKSI__1C464B41BDCA01E5] PRIMARY KEY CLUSTERED 
(
	[aks_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
CREATE TABLE [dbo].[SSD_BILDIRIM](
	[bil_id] [int] IDENTITY(1,1) NOT NULL,
	[bil_sebep] [int] NULL,
	[bil_urun] [int] NULL,
	[bil_musteri] [int] NULL,
	[bil_isim] [nvarchar](255) NULL,
	[bil_durum] [int] NULL,
	[bil_yapitip] [int] NULL,
	[bil_aksiyon] [int] NULL,
	[bil_yonlendiren] [int] NULL,
	[bil_aciklama] [nvarchar](1255) NULL,
	[bil_garanti] [nvarchar](5) NULL,
	[bil_kapamanotu] [nvarchar](1355) NULL,
	[bil_adet] [int] NULL,
	[bil_tarih] [date] NULL,
	[bildirim_kaptarih] [date] NULL,
	[bil_akstarih] [date] NULL,
	[bil_teshis_id] [int] NULL,
 CONSTRAINT [PK__SSD_BILD__F041ACB3125F0F8C] PRIMARY KEY CLUSTERED 
(
	[bil_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
CREATE TABLE [dbo].[SSD_BILDIRIM_LOG](
	[log_id] [int] IDENTITY(1,1) NOT NULL,
	[bil_id] [int] NOT NULL,
	[log_eski_durum] [int] NULL,
	[log_yeni_durum] [int] NOT NULL,
	[log_tarih] [datetime] NOT NULL,
	[log_personel_id] [int] NULL,
	[log_aciklama] [nvarchar](500) NULL,
PRIMARY KEY CLUSTERED 
(
	[log_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
ALTER TABLE [dbo].[SSD_BILDIRIM_LOG] ADD  DEFAULT (getdate()) FOR [log_tarih]
GO
CREATE TABLE [dbo].[SSD_DURUM](
	[durum_id] [int] IDENTITY(1,1) NOT NULL,
	[durum_ad] [nvarchar](100) NULL,
 CONSTRAINT [PK__SSD_DURU__AC7848F06CEF7159] PRIMARY KEY CLUSTERED 
(
	[durum_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
CREATE TABLE [dbo].[SSD_FORM_RESIM](
	[fr_id] [int] IDENTITY(1,1) NOT NULL,
	[fr_form_id] [int] NOT NULL,
	[fr_yol] [nvarchar](260) NOT NULL,
	[fr_tarih] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[fr_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
ALTER TABLE [dbo].[SSD_FORM_RESIM] ADD  DEFAULT (getdate()) FOR [fr_tarih]
GO
CREATE TABLE [dbo].[SSD_IADE](
	[iade_id] [int] IDENTITY(1,1) NOT NULL,
	[iade_servis] [nvarchar](55) NULL,
	[iade_gelen] [nvarchar](255) NULL,
	[iade_gelenadet] [int] NULL,
	[iade_giden] [nvarchar](255) NULL,
	[iade_gidenadet] [int] NULL,
	[iade_tarih] [datetime] NULL,
	[iade_bilgi] [nvarchar](555) NULL,
PRIMARY KEY CLUSTERED 
(
	[iade_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
CREATE TABLE [dbo].[SSD_MUSTERI](
	[mus_id] [int] IDENTITY(1,1) NOT NULL,
	[mus_isim] [nvarchar](100) NULL,
	[mus_tel] [nvarchar](20) NULL,
	[mus_il] [nvarchar](50) NULL,
	[mus_ilce] [nvarchar](50) NULL,
	[mus_adres] [nvarchar](255) NULL,
 CONSTRAINT [PK__SSD_MUST__D8DAA24F728E152D] PRIMARY KEY CLUSTERED 
(
	[mus_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
CREATE TABLE [dbo].[SSD_OPERATOR_KULLANICI](
	[ok_id] [int] IDENTITY(1,1) NOT NULL,
	[ok_email] [nvarchar](150) NOT NULL,
	[ok_sifre_hash] [nvarchar](200) NOT NULL,
	[ok_rol] [nvarchar](20) NOT NULL,
	[ok_dil] [nvarchar](5) NOT NULL,
	[ok_aktif] [bit] NOT NULL,
	[ok_olusturma] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[ok_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[ok_email] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
ALTER TABLE [dbo].[SSD_OPERATOR_KULLANICI] ADD  DEFAULT ('User') FOR [ok_rol]
GO
ALTER TABLE [dbo].[SSD_OPERATOR_KULLANICI] ADD  DEFAULT ('tr') FOR [ok_dil]
GO
ALTER TABLE [dbo].[SSD_OPERATOR_KULLANICI] ADD  DEFAULT ((1)) FOR [ok_aktif]
GO
ALTER TABLE [dbo].[SSD_OPERATOR_KULLANICI] ADD  DEFAULT (getdate()) FOR [ok_olusturma]
GO
CREATE TABLE [dbo].[SSD_PERSONEL](
	[personel_id] [int] IDENTITY(1,1) NOT NULL,
	[personel_ad] [nvarchar](100) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[personel_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
CREATE TABLE [dbo].[SSD_PUSH_ABONELIK](
	[pa_id] [int] IDENTITY(1,1) NOT NULL,
	[pa_kullanici_id] [int] NOT NULL,
	[pa_endpoint] [nvarchar](500) NOT NULL,
	[pa_p256dh] [nvarchar](200) NOT NULL,
	[pa_auth] [nvarchar](100) NOT NULL,
	[pa_olusturma] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[pa_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING ON

GO
CREATE NONCLUSTERED INDEX [IX_PA_ENDPOINT] ON [dbo].[SSD_PUSH_ABONELIK]
(
	[pa_endpoint] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
CREATE NONCLUSTERED INDEX [IX_PA_KULLANICI] ON [dbo].[SSD_PUSH_ABONELIK]
(
	[pa_kullanici_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
ALTER TABLE [dbo].[SSD_PUSH_ABONELIK] ADD  DEFAULT (getdate()) FOR [pa_olusturma]
GO
CREATE TABLE [dbo].[SSD_SECIM](
	[secim_id] [int] IDENTITY(1,1) NOT NULL,
	[secim_ad] [nvarchar](50) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[secim_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
CREATE TABLE [dbo].[SSD_SERVIS](
	[servis_id] [int] IDENTITY(1,1) NOT NULL,
	[servis_adi] [nvarchar](100) NULL,
	[servis_il] [nvarchar](100) NULL,
	[servis_tel] [nvarchar](20) NULL,
	[servis_bilgi] [nvarchar](455) NULL,
	[servis_statu] [nvarchar](50) NULL,
	[servis_bilgi2] [nvarchar](655) NULL,
 CONSTRAINT [PK__SSD_SERV__DA7698915323BB51] PRIMARY KEY CLUSTERED 
(
	[servis_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
CREATE TABLE [dbo].[SSD_SERVIS_FORM](
	[sf_id] [int] IDENTITY(1,1) NOT NULL,
	[sf_no] [nvarchar](20) NULL,
	[sf_aksiyon_id] [int] NOT NULL,
	[sf_bildirim_id] [int] NOT NULL,
	[sf_servis_id] [int] NOT NULL,
	[sf_kullanici_id] [int] NULL,
	[sf_tarih] [datetime] NOT NULL,
	[sf_musteri_adsoyad] [nvarchar](150) NULL,
	[sf_musteri_tel] [nvarchar](30) NULL,
	[sf_musteri_adres] [nvarchar](300) NULL,
	[sf_urun_model] [nvarchar](150) NULL,
	[sf_satinalma_tarih] [nvarchar](50) NULL,
	[sf_musteri_sikayeti] [nvarchar](1000) NULL,
	[sf_ariza_aciklamasi] [nvarchar](1000) NULL,
	[sf_garanti_kapsaminda] [bit] NULL,
	[sf_hata_sebebi] [tinyint] NULL,
	[sf_yapilan_hizmet] [nvarchar](1000) NULL,
	[sf_yapilan_km] [decimal](8, 1) NULL,
	[sf_hizmet_tutari] [decimal](10, 2) NULL,
	[sf_sonuc_giderildi] [bit] NULL,
	[sf_sonuc_aciklama] [nvarchar](500) NULL,
	[sf_ts_imza_yolu] [nvarchar](260) NULL,
	[sf_musteri_imza_yolu] [nvarchar](260) NULL,
	[sf_ssd_imza_yolu] [nvarchar](260) NULL,
	[sf_ucret_alindi] [bit] NULL,
	[sf_servis_memnun] [bit] NULL,
	[sf_urun_memnun] [bit] NULL,
	[sf_tavsiye_eder] [bit] NULL,
	[sf_olusturma] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[sf_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
ALTER TABLE [dbo].[SSD_SERVIS_FORM] ADD  DEFAULT (getdate()) FOR [sf_tarih]
GO
ALTER TABLE [dbo].[SSD_SERVIS_FORM] ADD  DEFAULT (getdate()) FOR [sf_olusturma]
GO
CREATE TABLE [dbo].[SSD_SERVIS_KULLANICI](
	[sk_id] [int] IDENTITY(1,1) NOT NULL,
	[sk_servis_id] [int] NOT NULL,
	[sk_ad] [nvarchar](100) NOT NULL,
	[sk_email] [nvarchar](100) NOT NULL,
	[sk_sifre_hash] [nvarchar](200) NOT NULL,
	[sk_aktif] [bit] NOT NULL,
	[sk_olusturma] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[sk_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[sk_email] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
ALTER TABLE [dbo].[SSD_SERVIS_KULLANICI] ADD  DEFAULT ((1)) FOR [sk_aktif]
GO
ALTER TABLE [dbo].[SSD_SERVIS_KULLANICI] ADD  DEFAULT (getdate()) FOR [sk_olusturma]
GO
CREATE TABLE [dbo].[SSD_TESHIS](
	[teshis_id] [int] IDENTITY(1,1) NOT NULL,
	[teshis_ad] [nvarchar](100) NULL,
 CONSTRAINT [PK_SsdTeshis] PRIMARY KEY CLUSTERED 
(
	[teshis_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
CREATE TABLE [dbo].[SSD_TIP](
	[tip_id] [int] IDENTITY(1,1) NOT NULL,
	[tip_ad] [nvarchar](100) NULL,
	[tip_acik] [nvarchar](255) NULL,
 CONSTRAINT [PK__SSD_TIP__377877B2EB3FB516] PRIMARY KEY CLUSTERED 
(
	[tip_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
CREATE TABLE [dbo].[SSD_URUN](
	[urun_id] [int] IDENTITY(1,1) NOT NULL,
	[urun_ad] [nvarchar](400) NULL,
	[urun_kod] [nvarchar](50) NULL,
 CONSTRAINT [PK__SSD_URUN__933C200A8CAECE92] PRIMARY KEY CLUSTERED 
(
	[urun_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
CREATE TABLE [dbo].[SSD_YAPITIP](
	[yapi_id] [int] IDENTITY(1,1) NOT NULL,
	[yapi_ad] [nvarchar](100) NULL,
 CONSTRAINT [PK__SSD_YAPI__4363741EF33840EC] PRIMARY KEY CLUSTERED 
(
	[yapi_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
CREATE TABLE [dbo].[SSD_YONLENDIREN](
	[yon_id] [int] IDENTITY(1,1) NOT NULL,
	[yon_cari] [nvarchar](100) NULL,
	[yon_kod] [nvarchar](100) NULL,
 CONSTRAINT [PK__SSD_YONL__7F63461A699AF1E3] PRIMARY KEY CLUSTERED 
(
	[yon_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
CREATE TABLE [dbo].[STOK_HAREKETLERI](
	[sh_id] [int] IDENTITY(1,1) NOT NULL,
	[sh_stokid] [int] NULL,
	[sh_miktar] [int] NULL,
	[sh_tarih] [datetime] NULL,
	[sh_guid] [nvarchar](200) NULL,
	[sh_kod] [nvarchar](50) NULL,
	[sh_adi] [nvarchar](200) NULL,
	[sh_birim] [nvarchar](50) NULL,
	[sh_tedarikci] [nvarchar](150) NULL,
	[sh_irsaliye] [nvarchar](50) NULL,
 CONSTRAINT [PK__STOK_HAR__0A63B6CB0318CC60] PRIMARY KEY CLUSTERED 
(
	[sh_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
CREATE TABLE [dbo].[STOKLAR](
	[s_id] [int] IDENTITY(1,1) NOT NULL,
	[s_adi] [nvarchar](100) NULL,
	[s_kod] [nvarchar](255) NULL,
	[s_guid] [nvarchar](200) NULL,
	[s_anakod] [nvarchar](255) NULL,
 CONSTRAINT [PK__STOKLAR__2F3684F48DC01341] PRIMARY KEY CLUSTERED 
(
	[s_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
ALTER TABLE [dbo].[GKK_KAYIT]  WITH NOCHECK ADD  CONSTRAINT [FK__GKK_KAYIT__gkk_s__77DFC722] FOREIGN KEY([gkk_stokhareketid])
REFERENCES [dbo].[STOK_HAREKETLERI] ([sh_id])
GO
ALTER TABLE [dbo].[GKK_KAYIT] NOCHECK CONSTRAINT [FK__GKK_KAYIT__gkk_s__77DFC722]
GO
ALTER TABLE [dbo].[KONTROL_KAYITLARI]  WITH CHECK ADD  CONSTRAINT [FK__KONTROL_K__kk_gk__7D98A078] FOREIGN KEY([kk_gkkid])
REFERENCES [dbo].[GKK_KAYIT] ([gkk_id])
GO
ALTER TABLE [dbo].[KONTROL_KAYITLARI] CHECK CONSTRAINT [FK__KONTROL_K__kk_gk__7D98A078]
GO
ALTER TABLE [dbo].[KONTROL_KAYITLARI]  WITH CHECK ADD  CONSTRAINT [FK__KONTROL_K__kk_kt__7E8CC4B1] FOREIGN KEY([kk_ktid])
REFERENCES [dbo].[KONTROL_TANIMLARI] ([kt_id])
GO
ALTER TABLE [dbo].[KONTROL_KAYITLARI] CHECK CONSTRAINT [FK__KONTROL_K__kk_kt__7E8CC4B1]
GO
ALTER TABLE [dbo].[KONTROL_TANIMLARI]  WITH CHECK ADD  CONSTRAINT [FK__KONTROL_T__kt_st__7ABC33CD] FOREIGN KEY([kt_stokid])
REFERENCES [dbo].[STOKLAR] ([s_id])
GO
ALTER TABLE [dbo].[KONTROL_TANIMLARI] CHECK CONSTRAINT [FK__KONTROL_T__kt_st__7ABC33CD]
GO
ALTER TABLE [dbo].[SSD_AKSIYON]  WITH CHECK ADD  CONSTRAINT [FK_Aksiyon_Bildirim] FOREIGN KEY([bil_id])
REFERENCES [dbo].[SSD_BILDIRIM] ([bil_id])
GO
ALTER TABLE [dbo].[SSD_AKSIYON] CHECK CONSTRAINT [FK_Aksiyon_Bildirim]
GO
ALTER TABLE [dbo].[SSD_AKSIYON]  WITH CHECK ADD  CONSTRAINT [FK_Aksiyon_Personel] FOREIGN KEY([aks_personel_id])
REFERENCES [dbo].[SSD_PERSONEL] ([personel_id])
GO
ALTER TABLE [dbo].[SSD_AKSIYON] CHECK CONSTRAINT [FK_Aksiyon_Personel]
GO
ALTER TABLE [dbo].[SSD_AKSIYON]  WITH CHECK ADD  CONSTRAINT [FK_Aksiyon_Servis] FOREIGN KEY([aks_servis_id])
REFERENCES [dbo].[SSD_SERVIS] ([servis_id])
GO
ALTER TABLE [dbo].[SSD_AKSIYON] CHECK CONSTRAINT [FK_Aksiyon_Servis]
GO
ALTER TABLE [dbo].[SSD_AKSIYON]  WITH CHECK ADD  CONSTRAINT [FK_Aksiyon_Urun] FOREIGN KEY([aks_urun_id])
REFERENCES [dbo].[SSD_URUN] ([urun_id])
GO
ALTER TABLE [dbo].[SSD_AKSIYON] CHECK CONSTRAINT [FK_Aksiyon_Urun]
GO
ALTER TABLE [dbo].[SSD_BILDIRIM]  WITH CHECK ADD  CONSTRAINT [FK__SSD_BILDI__bil_a__20ACD28B] FOREIGN KEY([bil_aksiyon])
REFERENCES [dbo].[SSD_AKSIYON] ([aks_id])
GO
ALTER TABLE [dbo].[SSD_BILDIRIM] CHECK CONSTRAINT [FK__SSD_BILDI__bil_a__20ACD28B]
GO
ALTER TABLE [dbo].[SSD_BILDIRIM]  WITH CHECK ADD  CONSTRAINT [FK__SSD_BILDI__bil_d__1EC48A19] FOREIGN KEY([bil_durum])
REFERENCES [dbo].[SSD_DURUM] ([durum_id])
GO
ALTER TABLE [dbo].[SSD_BILDIRIM] CHECK CONSTRAINT [FK__SSD_BILDI__bil_d__1EC48A19]
GO
ALTER TABLE [dbo].[SSD_BILDIRIM]  WITH CHECK ADD  CONSTRAINT [FK__SSD_BILDI__bil_m__1DD065E0] FOREIGN KEY([bil_musteri])
REFERENCES [dbo].[SSD_MUSTERI] ([mus_id])
GO
ALTER TABLE [dbo].[SSD_BILDIRIM] CHECK CONSTRAINT [FK__SSD_BILDI__bil_m__1DD065E0]
GO
ALTER TABLE [dbo].[SSD_BILDIRIM]  WITH CHECK ADD  CONSTRAINT [FK__SSD_BILDI__bil_s__1BE81D6E] FOREIGN KEY([bil_sebep])
REFERENCES [dbo].[SSD_TIP] ([tip_id])
GO
ALTER TABLE [dbo].[SSD_BILDIRIM] CHECK CONSTRAINT [FK__SSD_BILDI__bil_s__1BE81D6E]
GO
ALTER TABLE [dbo].[SSD_BILDIRIM]  WITH CHECK ADD  CONSTRAINT [FK__SSD_BILDI__bil_u__1CDC41A7] FOREIGN KEY([bil_urun])
REFERENCES [dbo].[SSD_URUN] ([urun_id])
GO
ALTER TABLE [dbo].[SSD_BILDIRIM] CHECK CONSTRAINT [FK__SSD_BILDI__bil_u__1CDC41A7]
GO
ALTER TABLE [dbo].[SSD_BILDIRIM]  WITH CHECK ADD  CONSTRAINT [FK__SSD_BILDI__bil_y__1FB8AE52] FOREIGN KEY([bil_yapitip])
REFERENCES [dbo].[SSD_YAPITIP] ([yapi_id])
GO
ALTER TABLE [dbo].[SSD_BILDIRIM] CHECK CONSTRAINT [FK__SSD_BILDI__bil_y__1FB8AE52]
GO
ALTER TABLE [dbo].[SSD_BILDIRIM]  WITH CHECK ADD  CONSTRAINT [FK__SSD_BILDI__bil_y__21A0F6C4] FOREIGN KEY([bil_yonlendiren])
REFERENCES [dbo].[SSD_YONLENDIREN] ([yon_id])
GO
ALTER TABLE [dbo].[SSD_BILDIRIM] CHECK CONSTRAINT [FK__SSD_BILDI__bil_y__21A0F6C4]
GO
ALTER TABLE [dbo].[SSD_BILDIRIM]  WITH CHECK ADD  CONSTRAINT [FK_Bildirim_Teshis] FOREIGN KEY([bil_teshis_id])
REFERENCES [dbo].[SSD_TESHIS] ([teshis_id])
GO
ALTER TABLE [dbo].[SSD_BILDIRIM] CHECK CONSTRAINT [FK_Bildirim_Teshis]
GO
ALTER TABLE [dbo].[SSD_BILDIRIM_LOG]  WITH CHECK ADD  CONSTRAINT [FK_BildirimLog_Bildirim] FOREIGN KEY([bil_id])
REFERENCES [dbo].[SSD_BILDIRIM] ([bil_id])
GO
ALTER TABLE [dbo].[SSD_BILDIRIM_LOG] CHECK CONSTRAINT [FK_BildirimLog_Bildirim]
GO
ALTER TABLE [dbo].[SSD_BILDIRIM_LOG]  WITH CHECK ADD  CONSTRAINT [FK_BildirimLog_Personel] FOREIGN KEY([log_personel_id])
REFERENCES [dbo].[SSD_PERSONEL] ([personel_id])
GO
ALTER TABLE [dbo].[SSD_BILDIRIM_LOG] CHECK CONSTRAINT [FK_BildirimLog_Personel]
GO
ALTER TABLE [dbo].[SSD_FORM_RESIM]  WITH CHECK ADD  CONSTRAINT [FK_FR_FORM] FOREIGN KEY([fr_form_id])
REFERENCES [dbo].[SSD_SERVIS_FORM] ([sf_id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[SSD_FORM_RESIM] CHECK CONSTRAINT [FK_FR_FORM]
GO
ALTER TABLE [dbo].[SSD_PUSH_ABONELIK]  WITH CHECK ADD  CONSTRAINT [FK_PA_KULLANICI] FOREIGN KEY([pa_kullanici_id])
REFERENCES [dbo].[SSD_SERVIS_KULLANICI] ([sk_id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[SSD_PUSH_ABONELIK] CHECK CONSTRAINT [FK_PA_KULLANICI]
GO
ALTER TABLE [dbo].[SSD_SERVIS_FORM]  WITH CHECK ADD  CONSTRAINT [FK_SF_AKSIYON] FOREIGN KEY([sf_aksiyon_id])
REFERENCES [dbo].[SSD_AKSIYON] ([aks_id])
GO
ALTER TABLE [dbo].[SSD_SERVIS_FORM] CHECK CONSTRAINT [FK_SF_AKSIYON]
GO
ALTER TABLE [dbo].[SSD_SERVIS_FORM]  WITH CHECK ADD  CONSTRAINT [FK_SF_BILDIRIM] FOREIGN KEY([sf_bildirim_id])
REFERENCES [dbo].[SSD_BILDIRIM] ([bil_id])
GO
ALTER TABLE [dbo].[SSD_SERVIS_FORM] CHECK CONSTRAINT [FK_SF_BILDIRIM]
GO
ALTER TABLE [dbo].[SSD_SERVIS_FORM]  WITH CHECK ADD  CONSTRAINT [FK_SF_SERVIS] FOREIGN KEY([sf_servis_id])
REFERENCES [dbo].[SSD_SERVIS] ([servis_id])
GO
ALTER TABLE [dbo].[SSD_SERVIS_FORM] CHECK CONSTRAINT [FK_SF_SERVIS]
GO
ALTER TABLE [dbo].[SSD_SERVIS_KULLANICI]  WITH CHECK ADD  CONSTRAINT [FK_SK_SERVIS] FOREIGN KEY([sk_servis_id])
REFERENCES [dbo].[SSD_SERVIS] ([servis_id])
GO
ALTER TABLE [dbo].[SSD_SERVIS_KULLANICI] CHECK CONSTRAINT [FK_SK_SERVIS]
GO
ALTER TABLE [dbo].[STOK_HAREKETLERI]  WITH CHECK ADD  CONSTRAINT [FK__STOK_HARE__sh_st__75035A77] FOREIGN KEY([sh_stokid])
REFERENCES [dbo].[STOKLAR] ([s_id])
GO
ALTER TABLE [dbo].[STOK_HAREKETLERI] CHECK CONSTRAINT [FK__STOK_HARE__sh_st__75035A77]
GO
