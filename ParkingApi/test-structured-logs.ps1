# ==========================================
# Script de démonstration - Exercice 2
# Logs Structurés
# ==========================================

$baseUrl = "http://localhost:5217"
$ErrorActionPreference = "SilentlyContinue"

Write-Host ""
Write-Host "🎯 DÉMONSTRATION DES LOGS STRUCTURÉS" -ForegroundColor Cyan
Write-Host "====================================" -ForegroundColor Cyan
Write-Host ""

# Vérifier que l'API est accessible
Write-Host "🔍 Vérification de l'API..." -ForegroundColor Cyan
try {
    $ping = Invoke-RestMethod -Uri "$baseUrl/api/health/ping" -Method Get
    Write-Host "✓ API accessible : $($ping.data.message)" -ForegroundColor Green
    Write-Host ""
}
catch {
    Write-Host "❌ L'API n'est pas accessible. Assurez-vous qu'elle est démarrée." -ForegroundColor Red
    Write-Host "   Lancez l'application avec : F5 dans Visual Studio" -ForegroundColor Yellow
    exit 1
}

Write-Host "📋 Ce script va effectuer plusieurs opérations pour générer des logs structurés." -ForegroundColor Yellow
Write-Host "   Observez les logs dans la console de Visual Studio !" -ForegroundColor Yellow
Write-Host ""
Start-Sleep -Seconds 2

# ==========================================
# TEST 1 : GET avec pagination
# ==========================================
Write-Host "TEST 1 : GET /api/place?page=1&pageSize=5" -ForegroundColor Cyan
Write-Host "==========================================" -ForegroundColor Cyan
Write-Host "📊 Logs attendus : Page, PageSize, Count, DurationMs, TotalItems" -ForegroundColor Yellow
Write-Host ""

try {
    $result = Invoke-RestMethod -Uri "$baseUrl/api/place?page=1&pageSize=5" -Method Get
    Write-Host "✓ Résultat : $($result.items.Count) places récupérées" -ForegroundColor Green
}
catch {
    Write-Host "❌ Erreur : $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host ""
Start-Sleep -Seconds 2

# ==========================================
# TEST 2 : GET places libres
# ==========================================
Write-Host "TEST 2 : GET /api/place/libres" -ForegroundColor Cyan
Write-Host "===============================" -ForegroundColor Cyan
Write-Host "📊 Logs attendus : PlacesLibres, TotalPlaces, TauxLibre" -ForegroundColor Yellow
Write-Host ""

try {
    $result = Invoke-RestMethod -Uri "$baseUrl/api/place/libres" -Method Get
    Write-Host "✓ Résultat : $($result.Count) places libres" -ForegroundColor Green
}
catch {
    Write-Host "❌ Erreur : $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host ""
Start-Sleep -Seconds 2

# ==========================================
# TEST 3 : GET résumé
# ==========================================
Write-Host "TEST 3 : GET /api/place/resume" -ForegroundColor Cyan
Write-Host "===============================" -ForegroundColor Cyan
Write-Host "📊 Logs attendus : Total, Libres, Occupees, TauxOccupation" -ForegroundColor Yellow
Write-Host ""

try {
    $result = Invoke-RestMethod -Uri "$baseUrl/api/place/resume" -Method Get
    Write-Host "✓ Résultat : $($result.Total) places, $($result.Libres) libres, $($result.Occupees) occupées" -ForegroundColor Green
    Write-Host "  Taux d'occupation : $($result.TauxOccupation)%" -ForegroundColor Yellow
}
catch {
    Write-Host "❌ Erreur : $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host ""
Start-Sleep -Seconds 2

# ==========================================
# TEST 4 : GET place par ID
# ==========================================
Write-Host "TEST 4 : GET /api/place/1" -ForegroundColor Cyan
Write-Host "=========================" -ForegroundColor Cyan
Write-Host "📊 Logs attendus : PlaceId, Numero, Etage, EstOccupee" -ForegroundColor Yellow
Write-Host ""

try {
    $result = Invoke-RestMethod -Uri "$baseUrl/api/place/1" -Method Get
    Write-Host "✓ Résultat : Place n°$($result.Numero), Étage $($result.Etage), État : $(if ($result.EstOccupee) { 'Occupée' } else { 'Libre' })" -ForegroundColor Green
}
catch {
    Write-Host "❌ Erreur : $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host ""
Start-Sleep -Seconds 2

# ==========================================
# TEST 5 : GET places d'un étage
# ==========================================
Write-Host "TEST 5 : GET /api/place/etage/1" -ForegroundColor Cyan
Write-Host "================================" -ForegroundColor Cyan
Write-Host "📊 Logs attendus : Etage, Total, Occupees, Libres" -ForegroundColor Yellow
Write-Host ""

try {
    $result = Invoke-RestMethod -Uri "$baseUrl/api/place/etage/1" -Method Get
    Write-Host "✓ Résultat : $($result.Count) places à l'étage 1" -ForegroundColor Green
}
catch {
    Write-Host "❌ Erreur : $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host ""
Start-Sleep -Seconds 2

# ==========================================
# TEST 6 : POST créer une place
# ==========================================
Write-Host "TEST 6 : POST /api/place" -ForegroundColor Cyan
Write-Host "========================" -ForegroundColor Cyan
Write-Host "📊 Logs attendus : Numero, Etage, Description (avant), PlaceId (après)" -ForegroundColor Yellow
Write-Host ""

try {
    $body = @{
        numero = 900 + (Get-Random -Maximum 99)
        etage = 9
        description = "Place de test - Logs structurés"
    } | ConvertTo-Json

    $result = Invoke-RestMethod -Uri "$baseUrl/api/place" `
        -Method Post `
        -Body $body `
        -ContentType "application/json"
    
    $placeId = $result.data.Id
    Write-Host "✓ Résultat : Place créée avec ID $placeId" -ForegroundColor Green
}
catch {
    Write-Host "⚠ Erreur (place peut déjà exister) : $($_.Exception.Message)" -ForegroundColor Yellow
    $placeId = 13  # Valeur par défaut
}

Write-Host ""
Start-Sleep -Seconds 2

# ==========================================
# TEST 7 : PUT occuper une place
# ==========================================
Write-Host "TEST 7 : PUT /api/place/$placeId (occuper)" -ForegroundColor Cyan
Write-Host "=========================================" -ForegroundColor Cyan
Write-Host "📊 Logs attendus : PlaceId, Numero, Etage, NouvelEtat" -ForegroundColor Yellow
Write-Host ""

try {
    $body = @{ estOccupee = $true } | ConvertTo-Json
    $result = Invoke-RestMethod -Uri "$baseUrl/api/place/$placeId" `
        -Method Put `
        -Body $body `
        -ContentType "application/json"
    
    Write-Host "✓ Résultat : Place $placeId occupée" -ForegroundColor Green
}
catch {
    Write-Host "⚠ Erreur : $($_.Exception.Message)" -ForegroundColor Yellow
}

Write-Host ""
Start-Sleep -Seconds 2

# ==========================================
# TEST 8 : PUT libérer une place
# ==========================================
Write-Host "TEST 8 : PUT /api/place/$placeId (libérer)" -ForegroundColor Cyan
Write-Host "=========================================" -ForegroundColor Cyan
Write-Host "📊 Logs attendus : PlaceId, Numero, Etage, NouvelEtat" -ForegroundColor Yellow
Write-Host ""

try {
    $body = @{ estOccupee = $false } | ConvertTo-Json
    $result = Invoke-RestMethod -Uri "$baseUrl/api/place/$placeId" `
        -Method Put `
        -Body $body `
        -ContentType "application/json"
    
    Write-Host "✓ Résultat : Place $placeId libérée" -ForegroundColor Green
}
catch {
    Write-Host "⚠ Erreur : $($_.Exception.Message)" -ForegroundColor Yellow
}

Write-Host ""
Start-Sleep -Seconds 2

# ==========================================
# TEST 9 : DELETE supprimer une place
# ==========================================
Write-Host "TEST 9 : DELETE /api/place/$placeId" -ForegroundColor Cyan
Write-Host "===================================" -ForegroundColor Cyan
Write-Host "📊 Logs attendus : PlaceId, Numero, Etage, EtatActuel (avant suppression)" -ForegroundColor Yellow
Write-Host ""

try {
    Invoke-RestMethod -Uri "$baseUrl/api/place/$placeId" `
        -Method Delete
    
    Write-Host "✓ Résultat : Place $placeId supprimée" -ForegroundColor Green
}
catch {
    Write-Host "⚠ Erreur : $($_.Exception.Message)" -ForegroundColor Yellow
}

Write-Host ""
Start-Sleep -Seconds 2

# ==========================================
# TEST 10 : GET place inexistante (404)
# ==========================================
Write-Host "TEST 10 : GET /api/place/999 (erreur 404)" -ForegroundColor Cyan
Write-Host "==========================================" -ForegroundColor Cyan
Write-Host "📊 Logs attendus : PlaceId (avec log Warning)" -ForegroundColor Yellow
Write-Host ""

try {
    $result = Invoke-RestMethod -Uri "$baseUrl/api/place/999" -Method Get
}
catch {
    Write-Host "✓ Erreur 404 attendue (normal)" -ForegroundColor Green
    Write-Host "  Log Warning généré avec PlaceId: 999" -ForegroundColor Yellow
}

Write-Host ""
Start-Sleep -Seconds 2

# ==========================================
# RÉCAPITULATIF
# ==========================================
Write-Host ""
Write-Host "📋 RÉCAPITULATIF" -ForegroundColor Cyan
Write-Host "================" -ForegroundColor Cyan
Write-Host ""
Write-Host "✓ 10 tests effectués générant des logs structurés" -ForegroundColor Green
Write-Host ""
Write-Host "📊 Propriétés structurées générées :" -ForegroundColor Yellow
Write-Host "   • Page, PageSize, Count, DurationMs" -ForegroundColor White
Write-Host "   • PlacesLibres, TotalPlaces, TauxLibre" -ForegroundColor White
Write-Host "   • Total, Libres, Occupees, TauxOccupation" -ForegroundColor White
Write-Host "   • PlaceId, Numero, Etage, EstOccupee" -ForegroundColor White
Write-Host "   • NouvelEtat, EtatActuel, Description" -ForegroundColor White
Write-Host ""
Write-Host "🔍 Consultez maintenant les logs dans :" -ForegroundColor Cyan
Write-Host "   • Visual Studio → Output window → Show output from: Debug" -ForegroundColor White
Write-Host "   • Fichiers de log (si configuré)" -ForegroundColor White
Write-Host "   • Elasticsearch/Application Insights (en production)" -ForegroundColor White
Write-Host ""
Write-Host "📖 Documentation complète : ParkingApi/EXERCICE-2-GUIDE.md" -ForegroundColor Cyan
Write-Host ""
Write-Host "✅ Démonstration terminée !" -ForegroundColor Green
Write-Host ""
