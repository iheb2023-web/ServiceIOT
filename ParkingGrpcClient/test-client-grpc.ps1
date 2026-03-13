# Script de test du client gRPC
# Lance le serveur et le client automatiquement

Write-Host "╔══════════════════════════════════════════╗" -ForegroundColor Cyan
Write-Host "║   TEST CLIENT/SERVEUR gRPC               ║" -ForegroundColor Cyan
Write-Host "╚══════════════════════════════════════════╝`n" -ForegroundColor Cyan

# Vérifier que nous sommes dans le bon répertoire
$rootPath = "D:\Mes études\Iset Mahdia\1ereIOT\Semestre 2\WebServices\ParkingIoT"
if (-not (Test-Path $rootPath)) {
    Write-Host "❌ Répertoire racine introuvable : $rootPath" -ForegroundColor Red
    exit 1
}

Set-Location $rootPath

# =============================================
# ÉTAPE 1 : Vérifier que le serveur est lancé
# =============================================

Write-Host "🔍 Vérification du serveur gRPC..." -ForegroundColor Yellow

$serverRunning = $false
try {
    $testConnection = Test-NetConnection -ComputerName localhost -Port 5001 -WarningAction SilentlyContinue -InformationLevel Quiet
    if ($testConnection) {
        Write-Host "✅ Le serveur gRPC est déjà en cours d'exécution (port 5001)" -ForegroundColor Green
        $serverRunning = $true
    }
}
catch {
    # Port fermé, serveur pas lancé
}

if (-not $serverRunning) {
    Write-Host "⚠️  Le serveur gRPC n'est pas en cours d'exécution" -ForegroundColor Yellow
    Write-Host "🚀 Lancement du serveur gRPC..." -ForegroundColor Cyan
    
    # Lancer le serveur dans une nouvelle fenêtre PowerShell
    Start-Process powershell -ArgumentList @"
        -NoExit 
        -Command
        cd '$rootPath\ParkingGrpc'
        Write-Host '╔══════════════════════════════════════════╗' -ForegroundColor Green
        Write-Host '║   SERVEUR gRPC EN COURS D''EXÉCUTION     ║' -ForegroundColor Green
        Write-Host '╚══════════════════════════════════════════╝' -ForegroundColor Green
        dotnet run
"@
    
    Write-Host "⏳ Attente du démarrage du serveur (5 secondes)..." -ForegroundColor Yellow
    Start-Sleep -Seconds 5
    
    # Vérifier à nouveau
    $serverRunning = Test-NetConnection -ComputerName localhost -Port 5001 -WarningAction SilentlyContinue -InformationLevel Quiet
    
    if ($serverRunning) {
        Write-Host "✅ Serveur lancé avec succès !`n" -ForegroundColor Green
    }
    else {
        Write-Host "❌ Impossible de démarrer le serveur" -ForegroundColor Red
        Write-Host "   Vérifiez manuellement dans une autre fenêtre PowerShell :" -ForegroundColor Yellow
        Write-Host "   cd ParkingGrpc" -ForegroundColor White
        Write-Host "   dotnet run" -ForegroundColor White
        exit 1
    }
}
else {
    Write-Host ""
}

# =============================================
# ÉTAPE 2 : Lancer le client gRPC
# =============================================

Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" -ForegroundColor Cyan
Write-Host "🎯 Lancement du client gRPC...`n" -ForegroundColor Cyan
Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" -ForegroundColor Cyan

Set-Location "$rootPath\ParkingGrpcClient"

# Lancer le client
dotnet run

# =============================================
# FIN
# =============================================

Write-Host "`n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" -ForegroundColor Cyan
Write-Host "✅ Tests terminés !" -ForegroundColor Green
Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" -ForegroundColor Cyan

Write-Host "`n💡 Pour relancer les tests, exécutez :" -ForegroundColor Yellow
Write-Host "   .\test-client-grpc.ps1`n" -ForegroundColor White
