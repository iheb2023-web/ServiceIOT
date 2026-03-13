# Script de test automatisé pour l'EXERCICE 3 - Statistiques du parking
# Usage: .\test-statistics.ps1

$baseUrl = "http://localhost:5217"
$ErrorActionPreference = "Continue"

Write-Host "`n======================================" -ForegroundColor Cyan
Write-Host "🧪 TEST EXERCICE 3 - STATISTIQUES" -ForegroundColor Cyan
Write-Host "======================================`n" -ForegroundColor Cyan

# Fonction pour afficher les résultats
function Show-TestResult {
    param(
        [string]$TestName,
        [bool]$Success,
        [string]$Details = ""
    )
    
    if ($Success) {
        Write-Host "✅ $TestName" -ForegroundColor Green
    } else {
        Write-Host "❌ $TestName" -ForegroundColor Red
    }
    
    if ($Details) {
        Write-Host "   $Details" -ForegroundColor Gray
    }
}

# Test 1: Vérifier que l'endpoint existe
Write-Host "`n📊 Test 1: Endpoint /api/place/stats existe" -ForegroundColor Yellow
try {
    $response = Invoke-WebRequest -Uri "$baseUrl/api/place/stats" -Method Get -ErrorAction Stop
    $success = $response.StatusCode -eq 200
    Show-TestResult -TestName "Endpoint accessible" -Success $success -Details "Status: $($response.StatusCode)"
} catch {
    Show-TestResult -TestName "Endpoint accessible" -Success $false -Details "Erreur: $($_.Exception.Message)"
    exit 1
}

# Test 2: Vérifier la structure de la réponse
Write-Host "`n📊 Test 2: Structure de la réponse" -ForegroundColor Yellow
try {
    $json = $response.Content | ConvertFrom-Json
    
    # Vérifier ApiResponse wrapper
    $hasSuccess = $null -ne $json.success
    $hasMessage = $null -ne $json.message
    $hasData = $null -ne $json.data
    
    Show-TestResult -TestName "Wrapper ApiResponse présent" -Success ($hasSuccess -and $hasMessage -and $hasData)
    
    # Vérifier data.success = true
    $dataSuccess = $json.success -eq $true
    Show-TestResult -TestName "Succès de la requête" -Success $dataSuccess -Details "success: $($json.success)"
    
} catch {
    Show-TestResult -TestName "Structure de réponse" -Success $false -Details $_.Exception.Message
}

# Test 3: Vérifier les propriétés globales
Write-Host "`n📊 Test 3: Statistiques globales" -ForegroundColor Yellow
$data = $json.data

$hasTotal = $null -ne $data.nombreTotalPlaces
$hasOccupees = $null -ne $data.nombrePlacesOccupees
$hasLibres = $null -ne $data.nombrePlacesLibres
$hasTaux = $null -ne $data.tauxOccupationGlobal
$hasTemps = $null -ne $data.tempsMoyenOccupationGlobal
$hasNbEtages = $null -ne $data.nombreEtages
$hasDate = $null -ne $data.dateGeneration

Show-TestResult -TestName "nombreTotalPlaces présent" -Success $hasTotal -Details "Valeur: $($data.nombreTotalPlaces)"
Show-TestResult -TestName "nombrePlacesOccupees présent" -Success $hasOccupees -Details "Valeur: $($data.nombrePlacesOccupees)"
Show-TestResult -TestName "nombrePlacesLibres présent" -Success $hasLibres -Details "Valeur: $($data.nombrePlacesLibres)"
Show-TestResult -TestName "tauxOccupationGlobal présent" -Success $hasTaux -Details "Valeur: $($data.tauxOccupationGlobal)%"
Show-TestResult -TestName "tempsMoyenOccupationGlobal présent" -Success $hasTemps -Details "Valeur: $($data.tempsMoyenOccupationGlobal) min"
Show-TestResult -TestName "nombreEtages présent" -Success $hasNbEtages -Details "Valeur: $($data.nombreEtages)"
Show-TestResult -TestName "dateGeneration présent" -Success $hasDate -Details "Date: $($data.dateGeneration)"

# Test 4: Cohérence des chiffres
Write-Host "`n📊 Test 4: Cohérence mathématique" -ForegroundColor Yellow

$total = $data.nombreTotalPlaces
$occupees = $data.nombrePlacesOccupees
$libres = $data.nombrePlacesLibres
$somme = $occupees + $libres

$coherenceTotal = $somme -eq $total
Show-TestResult -TestName "Occupées + Libres = Total" -Success $coherenceTotal -Details "$occupees + $libres = $somme (attendu: $total)"

$tauxCalcule = if ($total -gt 0) { [Math]::Round(($occupees * 100.0 / $total), 2) } else { 0 }
$tauxRecu = $data.tauxOccupationGlobal
$coherenceTaux = [Math]::Abs($tauxCalcule - $tauxRecu) -lt 0.1
Show-TestResult -TestName "Taux d'occupation correct" -Success $coherenceTaux -Details "Calculé: $tauxCalcule%, Reçu: $tauxRecu%"

# Test 5: Statistiques par étage
Write-Host "`n📊 Test 5: Statistiques par étage" -ForegroundColor Yellow

$hasStatsEtages = $null -ne $data.statistiquesParEtage
Show-TestResult -TestName "statistiquesParEtage présent" -Success $hasStatsEtages

if ($hasStatsEtages) {
    $nbEtages = $data.statistiquesParEtage.Count
    Show-TestResult -TestName "Nombre d'étages cohérent" -Success ($nbEtages -eq $data.nombreEtages) -Details "Étages trouvés: $nbEtages"
    
    # Vérifier chaque étage
    $totalVerif = 0
    $occupeesVerif = 0
    
    foreach ($etageStats in $data.statistiquesParEtage) {
        $etageNum = $etageStats.etage
        Write-Host "`n   Étage $etageNum :" -ForegroundColor Cyan
        
        # Propriétés présentes
        $hasEtage = $null -ne $etageStats.etage
        $hasTotalEtage = $null -ne $etageStats.totalPlaces
        $hasOccupeesEtage = $null -ne $etageStats.placesOccupees
        $hasLibresEtage = $null -ne $etageStats.placesLibres
        $hasTauxEtage = $null -ne $etageStats.tauxOccupation
        $hasTempsEtage = $null -ne $etageStats.tempsMoyenOccupation
        
        Show-TestResult -TestName "   Toutes propriétés présentes" -Success ($hasEtage -and $hasTotalEtage -and $hasOccupeesEtage -and $hasLibresEtage -and $hasTauxEtage -and $hasTempsEtage)
        
        # Cohérence mathématique de l'étage
        $totalEtage = $etageStats.totalPlaces
        $occupeesEtage = $etageStats.placesOccupees
        $libresEtage = $etageStats.placesLibres
        $sommeEtage = $occupeesEtage + $libresEtage
        
        $coherenceEtage = $sommeEtage -eq $totalEtage
        Show-TestResult -TestName "   Cohérence étage $etageNum" -Success $coherenceEtage -Details "$occupeesEtage + $libresEtage = $sommeEtage (attendu: $totalEtage)"
        
        # Accumulation pour vérification globale
        $totalVerif += $totalEtage
        $occupeesVerif += $occupeesEtage
        
        # Afficher les valeurs
        Write-Host "      Total: $totalEtage | Occupées: $occupeesEtage | Libres: $libresEtage | Taux: $($etageStats.tauxOccupation)% | Temps moyen: $($etageStats.tempsMoyenOccupation) min" -ForegroundColor Gray
    }
    
    # Test 6: Cohérence entre global et somme des étages
    Write-Host "`n📊 Test 6: Cohérence global vs étages" -ForegroundColor Yellow
    
    $coherenceTotalGlobal = $totalVerif -eq $data.nombreTotalPlaces
    Show-TestResult -TestName "Total global = Somme des totaux par étage" -Success $coherenceTotalGlobal -Details "Somme: $totalVerif, Global: $($data.nombreTotalPlaces)"
    
    $coherenceOccupeesGlobal = $occupeesVerif -eq $data.nombrePlacesOccupees
    Show-TestResult -TestName "Occupées global = Somme des occupées par étage" -Success $coherenceOccupeesGlobal -Details "Somme: $occupeesVerif, Global: $($data.nombrePlacesOccupees)"
}

# Test 7: Temps d'occupation simulé
Write-Host "`n📊 Test 7: Temps d'occupation simulé" -ForegroundColor Yellow

$tempsGlobal = $data.tempsMoyenOccupationGlobal
$tempsValide = if ($data.nombrePlacesOccupees -gt 0) { $tempsGlobal -ge 20 -and $tempsGlobal -le 200 } else { $tempsGlobal -eq 0 }
Show-TestResult -TestName "Temps moyen global cohérent" -Success $tempsValide -Details "Valeur: $tempsGlobal min (attendu: 20-200 si places occupées, 0 sinon)"

foreach ($etageStats in $data.statistiquesParEtage) {
    $tempsEtage = $etageStats.tempsMoyenOccupation
    $tempsEtageValide = if ($etageStats.placesOccupees -gt 0) { $tempsEtage -ge 20 -and $tempsEtage -le 200 } else { $tempsEtage -eq 0 }
    Show-TestResult -TestName "Temps moyen étage $($etageStats.etage) cohérent" -Success $tempsEtageValide -Details "$tempsEtage min"
}

# Test 8: Vérifier les logs structurés
Write-Host "`n📊 Test 8: Logs structurés (vérifier dans Output > Debug)" -ForegroundColor Yellow
Write-Host "   Chercher: 'Statistiques calculées - TotalPlaces:'" -ForegroundColor Gray
Write-Host "   Propriétés attendues: TotalPlaces, Occupees, TauxOccupation, NombreEtages, DurationMs" -ForegroundColor Gray

# Résumé final
Write-Host "`n======================================" -ForegroundColor Cyan
Write-Host "📈 RÉSUMÉ DES STATISTIQUES" -ForegroundColor Cyan
Write-Host "======================================" -ForegroundColor Cyan
Write-Host "Total places:        $($data.nombreTotalPlaces)" -ForegroundColor White
Write-Host "Places occupées:     $($data.nombrePlacesOccupees)" -ForegroundColor Yellow
Write-Host "Places libres:       $($data.nombrePlacesLibres)" -ForegroundColor Green
Write-Host "Taux d'occupation:   $($data.tauxOccupationGlobal)%" -ForegroundColor $(if ($data.tauxOccupationGlobal -ge 80) { "Red" } else { "Green" })
Write-Host "Temps moyen:         $($data.tempsMoyenOccupationGlobal) minutes" -ForegroundColor White
Write-Host "Nombre d'étages:     $($data.nombreEtages)" -ForegroundColor White
Write-Host "Date génération:     $($data.dateGeneration)" -ForegroundColor Gray
Write-Host ""

# Détail par étage
Write-Host "Détail par étage:" -ForegroundColor White
foreach ($etageStats in $data.statistiquesParEtage) {
    $color = if ($etageStats.tauxOccupation -ge 80) { "Yellow" } else { "Green" }
    Write-Host "  Étage $($etageStats.etage): $($etageStats.placesOccupees)/$($etageStats.totalPlaces) occupées ($($etageStats.tauxOccupation)%) - Temps moyen: $($etageStats.tempsMoyenOccupation) min" -ForegroundColor $color
}

Write-Host "`n✅ Test EXERCICE 3 terminé !`n" -ForegroundColor Green
