# Script PowerShell để Publish Project Bookstore
# Sử dụng: .\Publish-Project.ps1 -OutputPath "C:\Publish\Bookstore"

param(
    [Parameter(Mandatory=$false)]
    [string]$OutputPath = ".\Publish",
    
    [Parameter(Mandatory=$false)]
    [string]$Configuration = "Release"
)

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Bookstore Project Publishing Script  " -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Kiểm tra xem có MSBuild không
$msbuildPath = "C:\Program Files\Microsoft Visual Studio\2022\Enterprise\MSBuild\Current\Bin\MSBuild.exe"
if (-not (Test-Path $msbuildPath)) {
    $msbuildPath = "C:\Program Files\Microsoft Visual Studio\2022\Professional\MSBuild\Current\Bin\MSBuild.exe"
}
if (-not (Test-Path $msbuildPath)) {
    $msbuildPath = "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe"
}
if (-not (Test-Path $msbuildPath)) {
    Write-Host "Không tìm thấy MSBuild. Vui lòng cài đặt Visual Studio." -ForegroundColor Red
    exit 1
}

Write-Host "Đang sử dụng MSBuild: $msbuildPath" -ForegroundColor Green

# Đường dẫn project file
$projectFile = ".\bookstore.csproj"
if (-not (Test-Path $projectFile)) {
    Write-Host "Không tìm thấy file project: $projectFile" -ForegroundColor Red
    exit 1
}

# Tạo thư mục output nếu chưa tồn tại
if (-not (Test-Path $OutputPath)) {
    New-Item -ItemType Directory -Path $OutputPath -Force | Out-Null
    Write-Host "Đã tạo thư mục: $OutputPath" -ForegroundColor Green
}

Write-Host ""
Write-Host "Bắt đầu build và publish project..." -ForegroundColor Yellow
Write-Host "Configuration: $Configuration" -ForegroundColor Yellow
Write-Host "Output Path: $OutputPath" -ForegroundColor Yellow
Write-Host ""

# Build và publish
try {
    $buildArgs = @(
        $projectFile,
        "/p:Configuration=$Configuration",
        "/p:PublishProfile=FolderProfile",
        "/p:PublishUrl=$OutputPath",
        "/p:WebPublishMethod=FileSystem",
        "/p:DeleteExistingFiles=True",
        "/p:PublishProvider=FileSystem",
        "/t:WebPublish",
        "/p:TargetFramework=net48",
        "/v:minimal"
    )
    
    & $msbuildPath $buildArgs
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host ""
        Write-Host "========================================" -ForegroundColor Green
        Write-Host "  Publish thành công!" -ForegroundColor Green
        Write-Host "========================================" -ForegroundColor Green
        Write-Host ""
        Write-Host "Files đã được publish vào: $OutputPath" -ForegroundColor Green
        Write-Host ""
        Write-Host "Các bước tiếp theo:" -ForegroundColor Yellow
        Write-Host "1. Kiểm tra connection string trong Web.config" -ForegroundColor Yellow
        Write-Host "2. Upload files lên server hoặc Azure" -ForegroundColor Yellow
        Write-Host "3. Chạy database migration" -ForegroundColor Yellow
        Write-Host "4. Cấu hình IIS hoặc Azure App Service" -ForegroundColor Yellow
        Write-Host ""
        
        # Kiểm tra file quan trọng
        $webConfig = Join-Path $OutputPath "Web.config"
        if (Test-Path $webConfig) {
            Write-Host "✓ Web.config đã được publish" -ForegroundColor Green
        } else {
            Write-Host "⚠ Không tìm thấy Web.config" -ForegroundColor Yellow
        }
        
        $binFolder = Join-Path $OutputPath "bin"
        if (Test-Path $binFolder) {
            $dllCount = (Get-ChildItem $binFolder -Filter "*.dll").Count
            Write-Host "✓ Bin folder chứa $dllCount DLL files" -ForegroundColor Green
        } else {
            Write-Host "⚠ Không tìm thấy bin folder" -ForegroundColor Yellow
        }
        
    } else {
        Write-Host ""
        Write-Host "Publish thất bại! Vui lòng kiểm tra lỗi ở trên." -ForegroundColor Red
        exit 1
    }
} catch {
    Write-Host ""
    Write-Host "Có lỗi xảy ra: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

Write-Host ""
Write-Host "Hoàn tất!" -ForegroundColor Green

