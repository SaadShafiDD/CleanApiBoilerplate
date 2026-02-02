<#
.SYNOPSIS
    Fully rename CleanApiBoilerplate to a new project name.
.DESCRIPTION
    This script renames:
    - Project folders
    - .csproj files
    - Namespaces in all .cs and .csproj files
    - Solution file (.sln) and updates project references
.PARAMETER NewName
    The new project name to replace 'Company.Template' across the boilerplate.
#>

param(
    [Parameter(Mandatory=$true)]
    [string]$NewName
)

Write-Host "`n=== Starting full boilerplate rename to '$NewName' ===`n"

# --------------------------
# Step 0: Define project folders
# --------------------------
$projects = @(
    "Company.Template.API",
    "Company.Template.Application",
    "Company.Template.Domain",
    "Company.Template.Infrastructure"
)

# --------------------------
# Step 1: Rename folders and .csproj files
# --------------------------
foreach ($proj in $projects) {
    if (-Not (Test-Path $proj)) {
        Write-Warning "Folder not found: $proj"
        continue
    }

    $newFolder = $proj -replace "Company.Template", $NewName

    # Rename folder
    Rename-Item -Path $proj -NewName $newFolder
    Write-Host "Folder renamed: $proj -> $newFolder"

    # Rename csproj inside folder
    $oldCsproj = Join-Path $newFolder ($proj + ".csproj")
    $newCsproj = Join-Path $newFolder ($newFolder + ".csproj")
    if (Test-Path $oldCsproj) {
        Rename-Item -Path $oldCsproj -NewName ($newFolder + ".csproj")
        Write-Host "csproj renamed: $oldCsproj -> $newCsproj"
    } else {
        Write-Warning "csproj not found inside: $newFolder"
    }
}

# --------------------------
# Step 2: Replace all namespaces inside .cs and .csproj files
# --------------------------
Get-ChildItem -Recurse -Include *.cs,*.csproj | ForEach-Object {
    (Get-Content $_.FullName) -replace 'Company.Template', $NewName | Set-Content $_.FullName
    Write-Host "Updated namespaces in: $($_.FullName)"
}

# --------------------------
# Step 3: Rename solution file (.sln)
# --------------------------
$slnFile = Get-ChildItem -Filter *.sln | Select-Object -First 1
if ($slnFile -ne $null) {
    $newSlnPath = Join-Path $slnFile.DirectoryName ($NewName + ".sln")
    Rename-Item $slnFile.FullName $newSlnPath
    Write-Host "Solution file renamed: $($slnFile.Name) -> $($newSlnPath)"
} else {
    Write-Warning "No solution file found in root folder!"
}

# --------------------------
# Step 4: Update solution project references
# --------------------------
# --------------------------
# Step 4: Update solution project references
# --------------------------
if (($newSlnPath -ne $null) -and (Test-Path $newSlnPath)) {

    # Remove old projects (ignore errors if they don't exist)
    foreach ($proj in $projects) {
        $oldProjPath = Join-Path $proj ($proj + ".csproj")
        dotnet sln $newSlnPath remove $oldProjPath 2>$null
    }

    # Add new renamed projects
    foreach ($proj in $projects) {
        $newProjFolder = $proj -replace "Company.Template", $NewName
        $newProjPath = Join-Path $newProjFolder ($newProjFolder + ".csproj")
        if (Test-Path $newProjPath) {
            dotnet sln $newSlnPath add $newProjPath
            Write-Host "Added project to solution: $newProjPath"
        }
    }
}

Write-Host "`n✅ Full boilerplate rename complete!"
Write-Host "Folders, csproj files, namespaces, and solution file updated to '$NewName'."
Write-Host "Next steps:"
Write-Host "1. Open the solution: $newSlnPath"
Write-Host "2. Build the Project"
Write-Host "3. Run Migrations"
Write-Host "4. Run API"