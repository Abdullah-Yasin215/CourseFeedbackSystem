
$oldName = "CourseFeedbackSystem"
$newName = "CourseFeedbackSystem"
$root = "c:\Users\yasin\Desktop\Project"

# 1. Replace content in files
Get-ChildItem -Path $root -Recurse -File | Where-Object { $_.Extension -match "\.(cs|cshtml|json|xml|config|ps1|ts|html|css|scss|sln|csproj)$" } | ForEach-Object {
    $content = Get-Content $_.FullName -Raw
    if ($content -match $oldName) {
        $content = $content -replace $oldName, $newName
        Set-Content -Path $_.FullName -Value $content -Encoding UTF8
        Write-Host "Updated content in: $($_.Name)"
    }
}

# 2. Rename directories (Depth first to avoid path not found)
# We need to loop until no more renames happen, or just do it carefully.
# Get all directories, sort by length descending to rename deepest first
$dirs = Get-ChildItem -Path $root -Recurse -Directory | Where-Object { $_.Name -match $oldName } | Sort-Object -Property FullName -Descending

foreach ($dir in $dirs) {
    if (Test-Path $dir.FullName) {
        $newDirName = $dir.Name -replace $oldName, $newName
        $newPath = Join-Path $dir.Parent.FullName $newDirName
        Rename-Item -Path $dir.FullName -NewName $newDirName
        Write-Host "Renamed Directory: $($dir.Name) -> $newDirName"
    }
}

# 3. Rename files
$files = Get-ChildItem -Path $root -Recurse -File | Where-Object { $_.Name -match $oldName }

foreach ($file in $files) {
    $newFileName = $file.Name -replace $oldName, $newName
    Rename-Item -Path $file.FullName -NewName $newFileName
    Write-Host "Renamed File: $($file.Name) -> $newFileName"
}


