$ErrorActionPreference = 'Stop'
$source = $PSScriptRoot
$root = [IO.Directory]::GetParent($source).FullName
$net = "$env:windir\Microsoft.NET\Framework64\v4.0.30319"
$preview = Join-Path $source 'Preview.exe'
$app = Join-Path $root '猫咪桌宠.exe'
$icon = Join-Path $source 'Tabby.ico'
$refs = @('/r:System.Drawing.dll','/r:System.Windows.Forms.dll',"/r:$net\WPF\WindowsBase.dll","/r:$net\WPF\PresentationCore.dll","/r:$net\WPF\PresentationFramework.dll","/r:$net\System.Xaml.dll")

Set-Location -LiteralPath $source
& "$net\csc.exe" /nologo /optimize+ /platform:x64 /main:Preview "/out:$preview" @refs Tabby.cs Pet.cs Preview.cs
if ($LASTEXITCODE) { throw '预览编译失败' }
Set-Location -LiteralPath $root
& $preview
if ($LASTEXITCODE) { throw '生成预览失败' }
Set-Location -LiteralPath $source
& "$net\csc.exe" /nologo /optimize+ /platform:x64 /target:winexe "/win32icon:$icon" "/out:$app" @refs Tabby.cs Pet.cs
if ($LASTEXITCODE) { throw '应用编译失败' }
Set-Location -LiteralPath $root
