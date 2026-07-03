# =========================================================================
# SCRIPT PARA COMPILAR PROYECTO .NET (.ASPX) PARA IA USANDO GITINGEST
# =========================================================================

# 1. Asegurar que gitingest esta instalado (vía módulo de python)
# Intentamos llamarlo directamente con python para evitar problemas de PATH
python -m gitingest --version > $null 2>&1
if (-not ($?)) {
    Write-Host "GitIngest no detectado en Python. Intentando instalar..." -ForegroundColor Yellow
    pip install gitingest
}

# 2. Crear archivo .gitingestignore temporal para limpiar el proyecto de .NET
$ignoreContent = @"
# Carpetas de compilacion y entorno de Visual Studio
bin/
obj/
.vs/
packages/
Properties/

# Archivos de usuario y configuracion local
*.user
*.suo
*.sln
*.csproj
*.pubxml

# Multimedia o archivos pesados comunes
*.png
*.jpg
*.jpeg
*.gif
*.ico
*.pdf
"@

Write-Host "Configurando filtros para excluir binarios de .NET..." -ForegroundColor Cyan
Set-Content -Path ".gitingestignore" -Value $ignoreContent

# 3. Definir el nombre del archivo de salida
$outputFile = "proyecto_net_contexto.md"

# 4. Ejecutar GitIngest usando el intérprete de Python directamente
Write-Host "Ejecutando GitIngest para compilar codigo (.aspx, .aspx.cs, web.config)..." -ForegroundColor Green
python -m gitingest . -o $outputFile

# 5. Limpieza del archivo de configuracion temporal
if (Test-Path ".gitingestignore") {
    Remove-Item ".gitingestignore"
}

# 6. Resultado
if (Test-Path $outputFile) {
    Write-Host "`nListo! Tu proyecto se ha consolidado en: $outputFile" -ForegroundColor Green
    Write-Host "Copie el contenido de ese archivo y peguelo en su IA." -ForegroundColor Cyan
} else {
    Write-Host "`nHubo un problema al generar el archivo." -ForegroundColor Red
}