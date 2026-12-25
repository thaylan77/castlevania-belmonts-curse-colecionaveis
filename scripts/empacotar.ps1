# Testa, compila e gera dist\Colecionaveis-PT-BR-<versão>.zip
param(
    [string]$GamePath = "C:\Program Files (x86)\Steam\steamapps\common\Castlevania Belmont's Curse",
    [string]$Dotnet = 'dotnet'
)
$ErrorActionPreference = 'Stop'
$raiz = Split-Path $PSScriptRoot
Push-Location $raiz
try {
    & $Dotnet run --project tests\MapAssist.Tests.csproj
    if ($LASTEXITCODE) { throw 'Os testes falharam.' }
    & $Dotnet build Colecionaveis.csproj -c Release "-p:GamePath=$GamePath"
    if ($LASTEXITCODE) { throw 'A compilação falhou.' }
    $versao = ([xml](Get-Content Colecionaveis.csproj -Raw)).SelectSingleNode('//Version').InnerText
    $zip = "$raiz\dist\Colecionaveis-PT-BR-$versao.zip"
    New-Item -ItemType Directory -Force dist | Out-Null
    if (Test-Path $zip) { Remove-Item $zip }
    Add-Type -AssemblyName System.IO.Compression, System.IO.Compression.FileSystem
    $arquivo = [IO.Compression.ZipFile]::Open($zip, 'Create')
    try {
        # Nomes com "/" para extrair corretamente em qualquer sistema.
        foreach ($item in @(
            @('bin\Release\net6.0\Colecionaveis.dll', 'BepInEx/plugins/Colecionaveis.dll'),
            @('docs\LEIA-ME.txt', 'LEIA-ME-Colecionaveis.txt'),
            @('LICENSE', 'LICENSE-Colecionaveis.txt'))) {
            [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($arquivo, "$raiz\$($item[0])", $item[1]) | Out-Null
        }
    } finally { $arquivo.Dispose() }
    "Pacote: $zip"
    "SHA-256: $((Get-FileHash $zip -Algorithm SHA256).Hash.ToLower())"
} finally { Pop-Location }
