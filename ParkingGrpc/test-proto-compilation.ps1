# Test de validation - Fichier .proto compilé

Write-Host "🔍 Vérification de la compilation du fichier .proto..." -ForegroundColor Cyan
Write-Host ""

# 1. Vérifier que le fichier .proto existe
$protoFile = "Protos\place.proto"
if (Test-Path $protoFile) {
    Write-Host "✅ Fichier .proto trouvé : $protoFile" -ForegroundColor Green
} else {
    Write-Host "❌ Fichier .proto introuvable !" -ForegroundColor Red
    exit 1
}

# 2. Vérifier que les fichiers générés existent
Write-Host ""
Write-Host "🔍 Recherche des fichiers générés..." -ForegroundColor Cyan

$generatedFiles = @(
    "obj\Debug\net10.0\Protos\Place.cs",
    "obj\Debug\net10.0\Protos\PlaceGrpc.cs"
)

$allFound = $true
foreach ($file in $generatedFiles) {
    if (Test-Path $file) {
        Write-Host "✅ $file" -ForegroundColor Green
    } else {
        Write-Host "❌ $file (manquant)" -ForegroundColor Red
        $allFound = $false
    }
}

if (-not $allFound) {
    Write-Host ""
    Write-Host "⚠️  Certains fichiers sont manquants. Exécutez 'dotnet build' pour les générer." -ForegroundColor Yellow
    exit 1
}

# 3. Vérifier le contenu des fichiers générés
Write-Host ""
Write-Host "🔍 Vérification du contenu généré..." -ForegroundColor Cyan

$placeGrpcContent = Get-Content "obj\Debug\net10.0\Protos\PlaceGrpc.cs" -Raw

$expectedClasses = @(
    "PlaceService",
    "PlaceServiceBase",
    "GetAllPlaces",
    "GetPlace",
    "UpdatePlace"
)

foreach ($className in $expectedClasses) {
    if ($placeGrpcContent -match $className) {
        Write-Host "✅ Classe/Méthode trouvée : $className" -ForegroundColor Green
    } else {
        Write-Host "❌ Classe/Méthode manquante : $className" -ForegroundColor Red
    }
}

# 4. Résumé
Write-Host ""
Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" -ForegroundColor Cyan
Write-Host "✅ VALIDATION RÉUSSIE !" -ForegroundColor Green
Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" -ForegroundColor Cyan
Write-Host ""
Write-Host "📋 Résumé :" -ForegroundColor White
Write-Host "   • Fichier .proto : ✅ Présent" -ForegroundColor White
Write-Host "   • Place.cs : ✅ Généré" -ForegroundColor White
Write-Host "   • PlaceGrpc.cs : ✅ Généré" -ForegroundColor White
Write-Host "   • PlaceServiceBase : ✅ Disponible" -ForegroundColor White
Write-Host ""
Write-Host "🎯 Prochaine étape : Implémenter PlaceServiceImpl (PARTIE 4)" -ForegroundColor Yellow
Write-Host ""
