<#
  Yalnızca YAPI dışa aktarır (tablo, sütun, varsayılan, PK/UQ/FK, indeks).
  Veri, istatistik/histogram, sorgu deposu, genişletilmiş özellik ve view YOKTUR.
  View'lar demo/sql/02_views.sql içinde elle, temiz olarak tutulur
  (kaynak view'larda gömülü ürün adları ve başka veritabanı adları vardı).

  Kullanım (bir kez, geliştirici makinesinde):
    powershell -File demo\tools\Export-Schema.ps1 -Server ".\SQLEXPRESS" -Database KaynakDb
#>
param(
    [Parameter(Mandatory)] [string] $Server,
    [Parameter(Mandatory)] [string] $Database,
    [string] $OutFile
)
$ErrorActionPreference = 'Stop'
if (-not $OutFile) { $OutFile = Join-Path (Split-Path -Parent $MyInvocation.MyCommand.Path) '..\sql\01_sema.sql' }
[void][System.Reflection.Assembly]::LoadWithPartialName('Microsoft.SqlServer.Smo')

$srv = New-Object Microsoft.SqlServer.Management.Smo.Server $Server
$db  = $srv.Databases[$Database]
if (-not $db) { throw "Veritabanı bulunamadı: $Database" }

$scripter = New-Object Microsoft.SqlServer.Management.Smo.Scripter $srv
$o = $scripter.Options
$o.ScriptSchema        = $true
$o.ScriptData          = $false
$o.Statistics          = $false
$o.OptimizerData       = $false
$o.ExtendedProperties  = $false
$o.Permissions         = $false
$o.IncludeDatabaseContext = $false
$o.NoCollation         = $true
$o.Default             = $true
$o.DriPrimaryKey       = $true
$o.DriUniqueKeys       = $true
$o.DriDefaults         = $true
$o.DriChecks           = $true
$o.DriForeignKeys      = $false   # FK'ler tüm tablolardan sonra
$o.Indexes             = $true
$o.NonClusteredIndexes = $true
$o.Triggers            = $false
$o.IncludeHeaders      = $false
$o.ToFileOnly          = $false

$tables = $db.Tables | Where-Object { -not $_.IsSystemObject } | Sort-Object Name
$sb = New-Object System.Text.StringBuilder
[void]$sb.AppendLine('/* Orion SSD - demo şeması (yalnızca yapı). Export-Schema.ps1 ile üretildi; elle düzenlemeyin. */')
[void]$sb.AppendLine('SET ANSI_NULLS ON;')
[void]$sb.AppendLine('SET QUOTED_IDENTIFIER ON;')
[void]$sb.AppendLine('GO')
foreach ($t in $tables) {
    foreach ($line in $scripter.Script($t)) {
        if ($line -match '^SET (ANSI_NULLS|QUOTED_IDENTIFIER)') { continue }
        [void]$sb.AppendLine($line); [void]$sb.AppendLine('GO')
    }
}
$o.ScriptSchema = $true
foreach ($t in $tables) {
    foreach ($fk in $t.ForeignKeys) {
        foreach ($line in $fk.Script()) { [void]$sb.AppendLine($line); [void]$sb.AppendLine('GO') }
    }
}
$full = [System.IO.Path]::GetFullPath($OutFile)
[System.IO.File]::WriteAllText($full, $sb.ToString(), (New-Object System.Text.UTF8Encoding $true))
Write-Host "Yazıldı: $full ($($tables.Count) tablo)"
