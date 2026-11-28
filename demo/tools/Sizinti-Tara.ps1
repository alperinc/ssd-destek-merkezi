<#
  Eski şirket izi taraması.
  Aranacak terimler demo/.yerel/sizinti-terimleri.txt dosyasındadır (her satır bir terim; # yorum).
  Bu dosya bilerek git dışındadır: eski şirketin ve kişilerin adlarını depoya yazmak başlı başına sızıntı olur.

  Tarananlar:
    - Demo veritabanındaki TÜM metin sütunları (her tablo, her satır)
    - Verilen klasörlerdeki metin dosyaları (yayın çıktısı, demo betikleri, günlükler)
    - Yayın çıktısındaki görsel/belge dosyaları (ad listesi; içerik elle kontrol edilmeli)
#>
param(
    [Parameter(Mandatory)] [string] $Sunucu,
    [Parameter(Mandatory)] [string] $Veritabani,
    [string[]] $Klasorler = @(),
    [string] $Depo  # verilirse git'te izlenen tüm kaynak dosyalar da taranır (view'lar yayında DLL'e derlendiği için)
)
$ErrorActionPreference = 'Stop'
$kok = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
$terimDosyasi = Join-Path $kok '.yerel\sizinti-terimleri.txt'
if (-not (Test-Path $terimDosyasi)) { throw "Terim dosyası yok: $terimDosyasi" }
$terimler = Get-Content $terimDosyasi -Encoding UTF8 | ForEach-Object { $_.Trim() } | Where-Object { $_ -and -not $_.StartsWith('#') }
$bulgu = 0

Write-Host "== Veritabanı: $Veritabani ($($terimler.Count) terim)" -ForegroundColor Cyan
# Tek sorgu: tüm tabloların tüm metin sütunları ve view tanımları, tüm terimlerle (dinamik SQL, sunucu tarafında)
$degerler = ($terimler | ForEach-Object { "(N'" + $_.Replace("'", "''") + "')" }) -join ','
$sorgu = @"
SET NOCOUNT ON;
DECLARE @t TABLE (terim nvarchar(200)); INSERT @t VALUES $degerler;
DECLARE @sql nvarchar(max) = N'';
SELECT @sql += N'UNION ALL SELECT ''' + s.name + '.' + t.name + '.' + c.name + N''' AS yer, x.terim, COUNT(*) AS n FROM '
     + QUOTENAME(s.name) + '.' + QUOTENAME(t.name) + N' CROSS JOIN #t x WHERE CAST(' + QUOTENAME(c.name)
     + N' AS nvarchar(max)) COLLATE Turkish_CI_AI LIKE N''%'' + x.terim + N''%'' GROUP BY x.terim '
FROM sys.columns c JOIN sys.tables t ON t.object_id=c.object_id JOIN sys.schemas s ON s.schema_id=t.schema_id
JOIN sys.types ty ON ty.user_type_id=c.user_type_id WHERE ty.name IN ('nvarchar','varchar','nchar','char','ntext','text');
SELECT terim INTO #t FROM @t;
SET @sql = N'SELECT yer, terim, n FROM (' + STUFF(@sql, 1, 10, N'') + N'
  UNION ALL SELECT ''view:'' + OBJECT_NAME(m.object_id), x.terim, 1 FROM sys.sql_modules m CROSS JOIN #t x
  WHERE m.definition COLLATE Turkish_CI_AI LIKE N''%'' + x.terim + N''%'') q';
EXEC (@sql);
"@
$sonuclar = & sqlcmd -S $Sunucu -E -d $Veritabani -b -f 65001 -h -1 -W -s '|' -Q $sorgu
if ($LASTEXITCODE -ne 0) { throw "Veritabanı taraması başarısız: $sonuclar" }
foreach ($s in $sonuclar) { if ($s -match '\|') { Write-Host "  BULGU $s" -ForegroundColor Red; $bulgu++ } }

$metinUzantilari = '.json', '.config', '.cshtml', '.html', '.htm', '.js', '.css', '.sql', '.ps1', '.cs', '.txt', '.md', '.log', '.xml', '.webmanifest', '.svg', '.resx', '.err'
$gorselUzantilari = '.png', '.jpg', '.jpeg', '.gif', '.ico', '.bmp', '.webp', '.pdf', '.docx', '.xlsx'
foreach ($k in $Klasorler) {
    if (-not (Test-Path $k)) { continue }
    Write-Host "== Klasör: $k" -ForegroundColor Cyan
    $dosyalar = Get-ChildItem $k -Recurse -File -ErrorAction SilentlyContinue |
        Where-Object { $_.FullName -notmatch '\\(bin|obj)\\' -and $_.FullName -notmatch '\\\.yerel\\sizinti-terimleri\.txt$' }
    # Üçüncü parti kütüphaneler (jQuery, Bootstrap) metin taramasından hariç: ör. HTML form doğrulama nitelikleri yanlış pozitif verir
    $metinDosyalari = $dosyalar | Where-Object { $_.FullName -notmatch '\\lib\\' }
    foreach ($d in $metinDosyalari | Where-Object { $metinUzantilari -contains $_.Extension.ToLower() }) {
        foreach ($t in $terimler) {
            if (Select-String -Path $d.FullName -Pattern ([regex]::Escape($t)) -SimpleMatch:$false -Quiet -Encoding UTF8) {
                Write-Host "  BULGU $($d.FullName): '$t'" -ForegroundColor Red; $bulgu++
            }
        }
    }
    $gorseller = $dosyalar | Where-Object { $gorselUzantilari -contains $_.Extension.ToLower() -and $_.FullName -notmatch '\\lib\\' }
    if ($gorseller) {
        Write-Host '  Görsel/belge dosyaları (içerik elle kontrol edilmeli):'
        $gorseller | ForEach-Object { Write-Host "    $($_.FullName.Substring($k.Length))" }
    }
}

if ($Depo) {
    Write-Host "== Git deposu (izlenen dosyalar): $Depo" -ForegroundColor Cyan
    $izlenen = & git -C $Depo ls-files --cached --others --exclude-standard | Where-Object { $_ -notmatch '(^|/)lib/' -and $metinUzantilari -contains [IO.Path]::GetExtension($_).ToLower() }
    foreach ($y in $izlenen) {
        $tam = Join-Path $Depo $y
        if (-not (Test-Path $tam)) { continue }
        foreach ($t in $terimler) {
            if (Select-String -Path $tam -Pattern ([regex]::Escape($t)) -Quiet -Encoding UTF8) { Write-Host "  BULGU ${y}: '$t'" -ForegroundColor Red; $bulgu++ }
        }
    }
}

if ($bulgu -eq 0) { Write-Host 'SONUÇ: eski şirket izi bulunmadı.' -ForegroundColor Green }
else { Write-Host "SONUÇ: $bulgu bulgu." -ForegroundColor Red; exit 1 }