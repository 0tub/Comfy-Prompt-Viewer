# Publishes ComfyPromptViewer for Windows x64 as a native AOT executable. Skia and HarfBuzz ship as .dll files beside
# it, so distribute the whole publish folder. Needs the Visual Studio C++ build tools.
$ErrorActionPreference = "Stop"

$publishDir = "src\ComfyPromptViewer\bin\Release\net10.0\win-x64\publish"

dotnet publish src\ComfyPromptViewer\ComfyPromptViewer.csproj -c Release -r win-x64 --self-contained true
if ($LASTEXITCODE -ne 0) {
    Write-Error "Publish failed. If you get a file access lock error, make sure the application is closed and try again."
}
Remove-Item "$publishDir\*.pdb" -ErrorAction SilentlyContinue

Write-Host "Published to $publishDir\"
