<#
  Orion SSD - demo ortamı yöneticisi.

  Komutlar:
    kur        Gizli ayar dosyasını (yoksa) üretir, boş demo veritabanını ve şemayı oluşturur.
    derle      API ve arayüzü demo/.calisma altına yayınlar (ayrı uygulama örneği).
    baslat     Demo API (5219) ve arayüzü (5300) başlatır.  -Hazirlik: engeller kapalı (yalnızca veri hazırlarken).
    durdur     Demo süreçlerini durdurur.
    hazirla    Veri hazırlayıcıyı çalıştırır (uygulamanın kendi formları/API'si üzerinden). Tekrar çalıştırılabilir.
    sifirla    Tüm satırları siler (şema kalır), yüklenen dosyaları temizler, hazırlık kipinde başlatır,
               veriyi yeniden hazırlar ve demo kipinde yeniden başlatır.
    sayim      Tablo satır sayılarını gösterir.
    sizinti    Demo veritabanında ve yayın klasörlerinde eski şirket izlerini arar.
    sifreler   Demo hesap şifrelerini YALNIZCA bu makinede gösterir.

  Örnek:  powershell -ExecutionPolicy Bypass -File demo\Demo.ps1 sifirla
#>
param(
    [Parameter(Position = 0, Mandatory)]
    [ValidateSet('kur', 'derle', 'baslat', 'durdur', 'hazirla', 'sifirla', 'sayim', 'sizinti', 'sifreler')]
    [string] $Komut,
    [switch] $Hazirlik
)
$ErrorActionPreference = 'Stop'
$Kok      = Split-Path -Parent $MyInvocation.MyCommand.Path
$Repo     = Split-Path -Parent $Kok
$Yerel    = Join-Path $Kok '.yerel'          # gitignore: gizli ayarlar, pid, günlükler
$Calisma  = Join-Path $Kok '.calisma'        # gitignore: yayınlanmış demo örnekleri
$GizliDosya = Join-Path $Yerel 'gizli.json'
$ApiPort = 5219; $UiPort = 5300
$ApiUrl = "http://localhost:$ApiPort"; $UiUrl = "http://localhost:$UiPort"

function Yaz($m, $renk = 'Gray') { Write-Host $m -ForegroundColor $renk }

function Rastgele([int] $uzunluk) {
    $harf = 'ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz23456789'.ToCharArray()
    $ozel = '!#%*+-=?@^_'.ToCharArray()
    $rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
    $b = New-Object byte[] ($uzunluk * 2)
    $rng.GetBytes($b)
    $s = -join (0..($uzunluk - 3) | ForEach-Object { $harf[$b[$_] % $harf.Length] })
    # en az bir rakam ve bir özel karakter garanti
    return $s + '7' + $ozel[$b[$uzunluk] % $ozel.Length]
}

function Gizli {
    if (-not (Test-Path $GizliDosya)) { throw "Gizli ayar dosyası yok. Önce: Demo.ps1 kur" }
    return Get-Content $GizliDosya -Raw -Encoding UTF8 | ConvertFrom-Json
}

function Baglanti($g) {
    if ($g.BaglantiDizesi) { return $g.BaglantiDizesi }
    return "Server=$($g.Sunucu);Initial Catalog=$($g.Veritabani);Trusted_Connection=True;TrustServerCertificate=True;"
}

function VeritabaniKorumasi($g) {
    if (-not ($g.Veritabani -like '*_Demo')) { throw "Güvenlik: hedef veritabanı adı '_Demo' ile bitmiyor ($($g.Veritabani)). İşlem durduruldu." }
}

function Sql($g, [string] $sorgu, [string] $vt = $null, [switch] $Dosya) {
    if (-not $vt) { $vt = $g.Veritabani }
    $arg = @('-S', $g.Sunucu, '-E', '-d', $vt, '-b', '-f', '65001', '-W', '-s', '|')
    if ($Dosya) { $arg += @('-i', $sorgu) } else { $arg += @('-Q', "SET NOCOUNT ON; $sorgu") }
    $cikti = & sqlcmd @arg 2>&1
    if ($LASTEXITCODE -ne 0) { throw "sqlcmd hatası:`n$($cikti -join "`n")" }
    return $cikti
}

function Sayim($g) {
    Sql $g @"
SELECT t.name AS tablo, SUM(p.rows) AS satir
FROM sys.tables t JOIN sys.partitions p ON p.object_id = t.object_id AND p.index_id IN (0,1)
GROUP BY t.name ORDER BY t.name;
"@
}

function OrtamDegiskenleri($g, [bool] $hazirlik) {
    $h = if ($hazirlik) { 'true' } else { 'false' }
    return @{
        api = @{
            ASPNETCORE_ENVIRONMENT        = 'Demo'
            ASPNETCORE_URLS               = $ApiUrl
            ConnectionStrings__connection = (Baglanti $g)
            ApiKey                        = $g.ApiKey
            Demo__HazirlikModu            = $h
        }
        ui = @{
            ASPNETCORE_ENVIRONMENT               = 'Demo'
            ASPNETCORE_URLS                      = $UiUrl
            ApiSettings__BaseUrl                 = $ApiUrl
            ApiSettings__ApiKey                  = $g.ApiKey
            Demo__HazirlikModu                   = $h
            Demo__Hesaplar__Yonetici__Sifre      = $g.Sifreler.Yonetici
            Demo__Hesaplar__Calisan__Sifre       = $g.Sifreler.Calisan
            Demo__Hesaplar__Izleyici__Sifre      = $g.Sifreler.Izleyici
            Demo__Hesaplar__Teknisyen__Sifre     = $g.Sifreler.Teknisyen
        }
    }
}

function SurecBaslat([string] $ad, [string] $klasor, [string] $dll, [hashtable] $env) {
    $log = Join-Path $Yerel "$ad.log"
    $eski = @{}
    foreach ($k in $env.Keys) { $eski[$k] = [Environment]::GetEnvironmentVariable($k, 'Process'); [Environment]::SetEnvironmentVariable($k, $env[$k], 'Process') }
    try {
        # cmd /c ile ShellExecute: çocuk süreç bu betiğin çıktı kanallarını miras almaz
        # (aksi hâlde betik çıktısı bir boruya bağlıyken komut, sunucular kapanana kadar dönmüyordu).
        $p = Start-Process -FilePath 'cmd.exe' -WorkingDirectory $klasor -WindowStyle Hidden -PassThru `
             -ArgumentList "/c dotnet `"$dll`" > `"$log`" 2> `"$log.err`""
    } finally {
        foreach ($k in $env.Keys) { [Environment]::SetEnvironmentVariable($k, $eski[$k], 'Process') }
    }
    return $p.Id
}

function Bekle([string] $url, [hashtable] $baslik = @{}, [int] $sn = 60) {
    $son = (Get-Date).AddSeconds($sn)
    while ((Get-Date) -lt $son) {
        try { $r = Invoke-WebRequest -Uri $url -Headers $baslik -UseBasicParsing -TimeoutSec 5; if ($r.StatusCode -lt 500) { return } } catch { }
        Start-Sleep -Milliseconds 700
    }
    throw "Zaman aşımı: $url yanıt vermedi. Günlükler: $Yerel"
}

function Durdur {
    $pidDosya = Join-Path $Yerel 'pid.json'
    if (Test-Path $pidDosya) {
        $p = Get-Content $pidDosya -Raw | ConvertFrom-Json
        foreach ($id in @($p.api, $p.ui)) { if ($id) { & cmd.exe /c "taskkill /PID $id /T /F >nul 2>&1" } }  # süreç zaten yoksa hata vermez
        Remove-Item $pidDosya -Force
    }
    # Port sahibi kalan demo süreçleri (önceki çalıştırmadan) de kapatılır
    foreach ($port in @($ApiPort, $UiPort)) {
        $baglar = Get-NetTCPConnection -LocalPort $port -State Listen -ErrorAction SilentlyContinue
        foreach ($b in $baglar) {
            $proc = Get-Process -Id $b.OwningProcess -ErrorAction SilentlyContinue
            if ($proc -and $proc.ProcessName -eq 'dotnet') { Stop-Process -Id $proc.Id -Force -ErrorAction SilentlyContinue }
        }
    }
    Yaz 'Demo süreçleri durduruldu.'
}

function Baslat([bool] $hazirlik) {
    $g = Gizli; VeritabaniKorumasi $g
    $apiDll = Join-Path $Calisma 'api\Orion_GKK_Api_Service.dll'
    $uiDll  = Join-Path $Calisma 'ui\Orion_GKK_UI.dll'
    if (-not (Test-Path $apiDll) -or -not (Test-Path $uiDll)) { throw "Yayın bulunamadı. Önce: Demo.ps1 derle" }
    Durdur
    $env = OrtamDegiskenleri $g $hazirlik
    $apiPid = SurecBaslat 'api' (Join-Path $Calisma 'api') $apiDll $env.api
    Bekle "$ApiUrl/api/Demo/durum" @{ 'X-Api-Key' = $g.ApiKey }
    $uiPid = SurecBaslat 'ui' (Join-Path $Calisma 'ui') $uiDll $env.ui
    Bekle "$UiUrl/Admin/Login"
    @{ api = $apiPid; ui = $uiPid } | ConvertTo-Json | Set-Content (Join-Path $Yerel 'pid.json') -Encoding UTF8
    $kip = if ($hazirlik) { 'HAZIRLIK (engeller kapalı)' } else { 'DEMO' }
    Yaz "Demo çalışıyor [$kip]  Arayüz: $UiUrl   API: $ApiUrl" 'Green'
}

function Hazirla {
    $g = Gizli; VeritabaniKorumasi $g
    $proje = Join-Path $Kok 'Orion.DemoSeed\Orion.DemoSeed.csproj'
    $env = @{
        DEMO_UI_URL = $UiUrl; DEMO_API_URL = $ApiUrl; DEMO_API_KEY = $g.ApiKey
        DEMO_BAGLANTI = (Baglanti $g)
        DEMO_SIFRE_YONETICI = $g.Sifreler.Yonetici; DEMO_SIFRE_CALISAN = $g.Sifreler.Calisan
        DEMO_SIFRE_IZLEYICI = $g.Sifreler.Izleyici; DEMO_SIFRE_TEKNISYEN = $g.Sifreler.Teknisyen
    }
    $eski = @{}
    foreach ($k in $env.Keys) { $eski[$k] = [Environment]::GetEnvironmentVariable($k, 'Process'); [Environment]::SetEnvironmentVariable($k, $env[$k], 'Process') }
    try {
        & dotnet run --project $proje -c Release
        if ($LASTEXITCODE -ne 0) { throw "Veri hazırlayıcı hata ile bitti (kod $LASTEXITCODE)." }
    } finally {
        foreach ($k in $env.Keys) { [Environment]::SetEnvironmentVariable($k, $eski[$k], 'Process') }
    }
}

New-Item -ItemType Directory -Force $Yerel | Out-Null

switch ($Komut) {
    'kur' {
        if (-not (Test-Path $GizliDosya)) {
            $g = [ordered]@{
                Sunucu     = '.\SQLEXPRESS'
                Veritabani = 'OrionSSD_Demo'
                ApiKey     = (Rastgele 40)
                Sifreler   = [ordered]@{ Yonetici = (Rastgele 20); Calisan = (Rastgele 20); Izleyici = (Rastgele 20); Teknisyen = (Rastgele 20) }
            }
            $g | ConvertTo-Json | Set-Content $GizliDosya -Encoding UTF8
            Yaz "Gizli ayarlar üretildi: $GizliDosya (git ve yayın dışında)" 'Yellow'
        }
        $g = Gizli; VeritabaniKorumasi $g
        $var = Sql $g "SELECT COUNT(*) FROM sys.databases WHERE name = N'$($g.Veritabani)';" 'master'
        if (($var | Select-Object -Last 1).Trim() -eq '0') {
            Sql $g "CREATE DATABASE [$($g.Veritabani)];" 'master' | Out-Null
            Yaz "Veritabanı oluşturuldu: $($g.Veritabani)"
        }
        $tablo = Sql $g "SELECT COUNT(*) FROM sys.tables;"
        if (($tablo | Select-Object -Last 1).Trim() -eq '0') {
            Sql $g (Join-Path $Kok 'sql\01_sema.sql') -Dosya | Out-Null
            Sql $g (Join-Path $Kok 'sql\02_views.sql') -Dosya | Out-Null
            Yaz 'Şema (yalnızca yapı) uygulandı.'
            $dolu = Sql $g "SELECT t.name FROM sys.tables t JOIN sys.partitions p ON p.object_id=t.object_id AND p.index_id IN (0,1) GROUP BY t.name HAVING SUM(p.rows) > 0;"
            if (($dolu | Where-Object { $_ -and $_ -notmatch '^-+$' -and $_ -ne 'name' }).Count -gt 0) { throw "Şema sonrası boş olmayan tablo var: $dolu" }
            Yaz 'Doğrulandı: şema kopyası sonrası tüm tablolar boş.' 'Green'
        }
        Sql $g (Join-Path $Kok 'sql\03_referans.sql') -Dosya | Out-Null
        Yaz 'Sabit kimlikli referans kayıtları (durum, aksiyon tipi) hazır.'
    }
    'derle' {
        foreach ($p in @(@('Orion_GKK_Api_Service', 'api'), @('Orion_GKK_UI', 'ui'))) {
            $hedef = Join-Path $Calisma $p[1]
            if (Test-Path $hedef) { Get-ChildItem $hedef -Exclude 'wwwroot' | Remove-Item -Recurse -Force }
            & dotnet publish (Join-Path $Repo "$($p[0])\$($p[0]).csproj") -c Release -o $hedef --nologo -v q
            if ($LASTEXITCODE -ne 0) { throw "Yayın başarısız: $($p[0])" }
        }
        # Yüklenen dosyalar (imza/fotoğraf) yayına kopyalanmaz; klasörler boş olarak oluşturulur.
        foreach ($k in 'imza', 'servisform') { New-Item -ItemType Directory -Force (Join-Path $Calisma "api\wwwroot\images\$k") | Out-Null }
        foreach ($yasak in @('appsettings.Development.json')) {
            if (Get-ChildItem $Calisma -Recurse -Filter $yasak) { throw "Güvenlik: yayın çıktısında $yasak var." }
        }
        Yaz "Yayınlandı: $Calisma" 'Green'
    }
    'baslat'  { Baslat $Hazirlik.IsPresent }
    'durdur'  { Durdur }
    'hazirla' { Hazirla }
    'sifirla' {
        $g = Gizli; VeritabaniKorumasi $g
        Durdur
        Sql $g @"
IF DB_NAME() NOT LIKE N'%[_]Demo' THROW 50000, N'Güvenlik: yalnızca _Demo veritabanı sıfırlanabilir.', 1;
EXEC sp_MSforeachtable 'ALTER TABLE ? NOCHECK CONSTRAINT ALL';
EXEC sp_MSforeachtable 'DELETE FROM ?';
EXEC sp_MSforeachtable 'ALTER TABLE ? WITH CHECK CHECK CONSTRAINT ALL';
DECLARE @t sysname, @s nvarchar(400);
DECLARE c CURSOR LOCAL FAST_FORWARD FOR
    SELECT QUOTENAME(OBJECT_SCHEMA_NAME(object_id)) + '.' + QUOTENAME(OBJECT_NAME(object_id))
    FROM sys.identity_columns WHERE last_value IS NOT NULL AND OBJECTPROPERTY(object_id, 'IsUserTable') = 1;
OPEN c; FETCH NEXT FROM c INTO @t;
WHILE @@FETCH_STATUS = 0 BEGIN SET @s = N'DBCC CHECKIDENT (''' + @t + N''', RESEED, 0) WITH NO_INFOMSGS'; EXEC (@s); FETCH NEXT FROM c INTO @t; END
CLOSE c; DEALLOCATE c;
"@ | Out-Null
        Sql $g (Join-Path $Kok 'sql\03_referans.sql') -Dosya | Out-Null
        $yuk = Join-Path $Calisma 'api\wwwroot\images'
        if (Test-Path $yuk) { Get-ChildItem $yuk -Recurse -File | Remove-Item -Force }
        Yaz 'Tüm satırlar silindi (şema korundu), yüklenen imza/fotoğraf dosyaları temizlendi.'
        Baslat $true
        Hazirla
        Baslat $false
        Sayim $g
    }
    'sayim'    { Sayim (Gizli) }
    'sizinti'  {
        $g = Gizli
        & (Join-Path $Kok 'tools\Sizinti-Tara.ps1') -Sunucu $g.Sunucu -Veritabani $g.Veritabani -Klasorler @($Calisma, (Join-Path $Repo 'demo')) -Depo $Repo
    }
    'sifreler' {
        $g = Gizli
        Yaz 'Bu değerleri paylaşmayın; yalnızca bu makinede gösterilir.' 'Yellow'
        foreach ($k in 'Yonetici', 'Calisan', 'Izleyici', 'Teknisyen') { '{0,-10} {1}' -f $k, $g.Sifreler.$k }
    }
}
