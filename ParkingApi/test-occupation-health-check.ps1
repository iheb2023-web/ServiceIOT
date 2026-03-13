# ==========================================
# Script de test automatisé - Exercice 1
# Health Check du Taux d'Occupation
# ==========================================

$baseUrl = "http://localhost:5217"
$ErrorActionPreference = "SilentlyContinue"

Write-Host ""
Write-Host "🧪 TEST DU HEALTH CHECK - TAUX D'OCCUPATION" -ForegroundColor Cyan
Write-Host "============================================" -ForegroundColor Cyan
Write-Host ""

# Fonction pour afficher le health check
function Show-HealthCheck {
    param([string]$TestName)
    
    Write-Host "📊 $TestName" -ForegroundColor Yellow
    Write-Host "   Vérification du health check..." -ForegroundColor Gray
    
    try {
        $health = Invoke-RestMethod -Uri "$baseUrl/api/health" -Method Get
        
        $occupationCheck = $health.data.checks | Where-Object { $_.name -eq "occupation_rate" }
        
        if ($occupationCheck) {
            $statusColor = switch ($occupationCheck.status) {
                "Healthy" { "Green" }
                "Degraded" { "Yellow" }
                "Unhealthy" { "Red" }
                default { "White" }
            }
            
            Write-Host "   ✓ Status: $($occupationCheck.status)" -ForegroundColor $statusColor
            Write-Host "   ✓ Description: $($occupationCheck.description)" -ForegroundColor Gray
            Write-Host "   ✓ Taux: $($occupationCheck.data.taux_occupation)%" -ForegroundColor Gray
            Write-Host "   ✓ Places occupées: $($occupationCheck.data.places_occupees)/$($occupationCheck.data.places_total)" -ForegroundColor Gray
            Write-Host "   ✓ Places libres: $($occupationCheck.data.places_libres)" -ForegroundColor Gray
        } else {
            Write-Host "   ⚠ Health check 'occupation_rate' non trouvé" -ForegroundColor Red
        }
    }
    catch {
        Write-Host "   ❌ Erreur lors de l'appel au health check: $($_.Exception.Message)" -ForegroundColor Red
    }
    
    Write-Host ""
}

# Fonction pour occuper/libérer des places
function Set-PlaceState {
    param(
        [int[]]$PlaceIds,
        [bool]$Occupied
    )
    
    $action = if ($Occupied) { "Occupation" } else { "Libération" }
    Write-Host "   $action de $($PlaceIds.Count) place(s)..." -ForegroundColor Gray
    
    foreach ($id in $PlaceIds) {
        try {
            $body = @{ estOccupee = $Occupied } | ConvertTo-Json
            Invoke-RestMethod -Uri "$baseUrl/api/place/$id" `
                -Method Put `
                -Body $body `
                -ContentType "application/json" | Out-Null
        }
        catch {
            Write-Host "   ⚠ Erreur sur place $id : $($_.Exception.Message)" -ForegroundColor Red
        }
    }
}

# Vérifier que l'API est accessible
Write-Host "🔍 Vérification de l'API..." -ForegroundColor Cyan
try {
    $ping = Invoke-RestMethod -Uri "$baseUrl/api/health/ping" -Method Get
    Write-Host "✓ API accessible : $($ping.data.message)" -ForegroundColor Green
    Write-Host ""
}
catch {
    Write-Host "❌ L'API n'est pas accessible. Assurez-vous qu'elle est démarrée." -ForegroundColor Red
    Write-Host "   Lancez l'application avec : dotnet run --project ParkingApi/ParkingApi.csproj" -ForegroundColor Yellow
    exit 1
}

# ==========================================
# TEST 1 : Taux faible (Healthy)
# ==========================================
Write-Host "TEST 1 : Taux d'occupation faible (< 80%)" -ForegroundColor Cyan
Write-Host "==========================================" -ForegroundColor Cyan

# Libérer toutes les places
Set-PlaceState -PlaceIds @(1..12) -Occupied $false

# Occuper seulement 4 places (33%)
Set-PlaceState -PlaceIds @(1..4) -Occupied $true

Show-HealthCheck "Résultat avec ~33% d'occupation"

Start-Sleep -Seconds 2

# ==========================================
# TEST 2 : Taux moyen (Degraded)
# ==========================================
Write-Host "TEST 2 : Taux d'occupation élevé (80-95%)" -ForegroundColor Cyan
Write-Host "===========================================" -ForegroundColor Cyan

# Occuper 10 places (83%)
Set-PlaceState -PlaceIds @(1..10) -Occupied $true

Show-HealthCheck "Résultat avec ~83% d'occupation"

Start-Sleep -Seconds 2

# ==========================================
# TEST 3 : Taux critique (Unhealthy)
# ==========================================
Write-Host "TEST 3 : Taux d'occupation critique (≥ 95%)" -ForegroundColor Cyan
Write-Host "==============================================" -ForegroundColor Cyan

# Occuper toutes les places (100%)
Set-PlaceState -PlaceIds @(1..12) -Occupied $true

Show-HealthCheck "Résultat avec 100% d'occupation"

# ==========================================
# RÉCAPITULATIF
# ==========================================
Write-Host ""
Write-Host "📋 RÉCAPITULATIF DES TESTS" -ForegroundColor Cyan
Write-Host "==========================" -ForegroundColor Cyan
Write-Host ""
Write-Host "✓ Test 1: Taux < 80%  → Devrait être Healthy" -ForegroundColor Green
Write-Host "✓ Test 2: Taux 80-95% → Devrait être Degraded" -ForegroundColor Yellow
Write-Host "✓ Test 3: Taux ≥ 95%  → Devrait être Unhealthy" -ForegroundColor Red
Write-Host ""

# Afficher le résumé du parking
Write-Host "📊 Résumé actuel du parking:" -ForegroundColor Cyan
try {
    $resume = Invoke-RestMethod -Uri "$baseUrl/api/place/resume" -Method Get
    Write-Host "   Total: $($resume.Total) places" -ForegroundColor Gray
    Write-Host "   Libres: $($resume.Libres) places" -ForegroundColor Green
    Write-Host "   Occupées: $($resume.Occupees) places" -ForegroundColor Red
    Write-Host "   Taux d'occupation: $($resume.TauxOccupation)%" -ForegroundColor Yellow
}
catch {
    Write-Host "   ⚠ Impossible de récupérer le résumé" -ForegroundColor Red
}

Write-Host ""
Write-Host "✅ Tests terminés !" -ForegroundColor Green
Write-Host ""
Write-Host "📖 Pour plus de détails, consultez : ParkingApi/EXERCICE-1-GUIDE.md" -ForegroundColor Cyan
Write-Host ""
