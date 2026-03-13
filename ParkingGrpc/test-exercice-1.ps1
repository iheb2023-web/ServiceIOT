# Script de test pour l'Exercice 1 - GetPlacesByEtage

Write-Host "╔══════════════════════════════════════════════════════════════╗" -ForegroundColor Cyan
Write-Host "║   TEST EXERCICE 1 : GetPlacesByEtage                         ║" -ForegroundColor Cyan
Write-Host "╚══════════════════════════════════════════════════════════════╝" -ForegroundColor Cyan
Write-Host ""

# Chemin de base
$baseDir = Split-Path -Parent $PSScriptRoot
$grpcServerDir = Join-Path $baseDir "ParkingGrpc"
$grpcClientDir = Join-Path $baseDir "ParkingGrpcClient"

# 1. Synchroniser le fichier .proto
Write-Host "📄 Étape 1 : Synchronisation du fichier .proto..." -ForegroundColor Yellow
$protoSource = Join-Path $grpcServerDir "Protos\place.proto"
$protoDestination = Join-Path $grpcClientDir "Protos\place.proto"

if (Test-Path $protoSource) {
    Copy-Item -Path $protoSource -Destination $protoDestination -Force
    Write-Host "✅ Fichier .proto synchronisé avec succès`n" -ForegroundColor Green
} else {
    Write-Host "❌ Fichier .proto source introuvable`n" -ForegroundColor Red
    exit 1
}

# 2. Compiler le serveur
Write-Host "🔨 Étape 2 : Compilation du serveur gRPC..." -ForegroundColor Yellow
Set-Location $grpcServerDir
$buildResult = dotnet build 2>&1 | Out-String

if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ Serveur compilé avec succès`n" -ForegroundColor Green
} else {
    Write-Host "❌ Erreur de compilation du serveur" -ForegroundColor Red
    Write-Host $buildResult
    exit 1
}

# 3. Compiler le client
Write-Host "🔨 Étape 3 : Compilation du client gRPC..." -ForegroundColor Yellow
Set-Location $grpcClientDir
$buildResult = dotnet build 2>&1 | Out-String

if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ Client compilé avec succès`n" -ForegroundColor Green
} else {
    Write-Host "❌ Erreur de compilation du client" -ForegroundColor Red
    Write-Host $buildResult
    exit 1
}

# 4. Vérifier si le serveur gRPC est déjà en cours d'exécution
Write-Host "🔍 Étape 4 : Vérification du serveur gRPC..." -ForegroundColor Yellow
$grpcProcess = Get-Process -Name "ParkingGrpc" -ErrorAction SilentlyContinue

if ($null -eq $grpcProcess) {
    Write-Host "⚠️  Le serveur gRPC n'est pas en cours d'exécution" -ForegroundColor Yellow
    Write-Host "📌 Veuillez démarrer le serveur dans un autre terminal :" -ForegroundColor Cyan
    Write-Host "   cd ParkingGrpc" -ForegroundColor White
    Write-Host "   dotnet run`n" -ForegroundColor White
    
    Write-Host "Appuyez sur Entrée une fois le serveur démarré..." -ForegroundColor Yellow
    Read-Host
} else {
    Write-Host "✅ Serveur gRPC en cours d'exécution (PID: $($grpcProcess.Id))`n" -ForegroundColor Green
}

# 5. Lancer le client pour tester
Write-Host "🚀 Étape 5 : Lancement du client gRPC avec Test 6..." -ForegroundColor Yellow
Write-Host "════════════════════════════════════════════════════════════════`n" -ForegroundColor Cyan

Set-Location $grpcClientDir
dotnet run

# Fin
Write-Host "`n════════════════════════════════════════════════════════════════" -ForegroundColor Cyan
Write-Host "✅ Test de l'Exercice 1 terminé !" -ForegroundColor Green
