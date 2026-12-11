<#
.SYNOPSIS
    Idempotent setup script for the dotnetbackendsql Clean Architecture Web API solution.
.DESCRIPTION
    Creates Directory.Build.props, Directory.Packages.props, the .sln file, and all five
    projects targeting net10.0 with Hybrid persistence (EF Core + Dapper on SQL Server)
    and JWT Bearer authentication.
#>

[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'

$solutionName = 'dotnetbackendsql'
$targetFramework = 'net10.0'

$domainProj = "src/$solutionName.Domain/$solutionName.Domain.csproj"
$applicationProj = "src/$solutionName.Application/$solutionName.Application.csproj"
$infrastructureProj = "src/$solutionName.Infrastructure/$solutionName.Infrastructure.csproj"
$webApiProj = "src/$solutionName.WebApi/$solutionName.WebApi.csproj"
$unitTestsProj = "tests/$solutionName.UnitTests/$solutionName.UnitTests.csproj"

function Invoke-DotNet {
    param(
        [Parameter(Mandatory = $true)]
        [string[]]$Arguments
    )

    & dotnet @Arguments
    if ($LASTEXITCODE -ne 0) {
        throw "dotnet command failed: dotnet $($Arguments -join ' ')"
    }
}

Write-Host "Scaffolding $solutionName ($targetFramework | Hybrid | SqlServer | JWT Bearer)..." -ForegroundColor Cyan

# 1. Directory.Build.props and Directory.Packages.props
$directoryBuildProps = @'
<Project>
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <AnalysisLevel>latest</AnalysisLevel>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
    <NuGetAudit>true</NuGetAudit>
    <NuGetAuditMode>all</NuGetAuditMode>
    <NuGetAuditLevel>low</NuGetAuditLevel>
  </PropertyGroup>
</Project>
'@
Set-Content -Path 'Directory.Build.props' -Value $directoryBuildProps -Encoding UTF8

$directoryPackagesProps = @'
<Project>
  <PropertyGroup>
    <ManagePackageVersionsCentrally>true</ManagePackageVersionsCentrally>
    <CentralPackageTransitivePinningEnabled>true</CentralPackageTransitivePinningEnabled>
  </PropertyGroup>
  <ItemGroup>
    <!-- Application -->
    <PackageVersion Include="FluentValidation.DependencyInjectionExtensions" Version="12.2.0" />

    <!-- Infrastructure (EF Core + Dapper + SQL Server) -->
    <PackageVersion Include="Dapper" Version="2.1.100" />
    <PackageVersion Include="Microsoft.Data.SqlClient" Version="6.1.8" />
    <PackageVersion Include="Microsoft.EntityFrameworkCore.Design" Version="10.0.16" />
    <PackageVersion Include="Microsoft.EntityFrameworkCore.SqlServer" Version="10.0.16" />
    <PackageVersion Include="Microsoft.EntityFrameworkCore.Tools" Version="10.0.16" />
    <PackageVersion Include="Microsoft.Extensions.Options.ConfigurationExtensions" Version="10.0.16" />

    <!-- WebApi (Swagger, Serilog, JWT Bearer) -->
    <PackageVersion Include="Microsoft.AspNetCore.Authentication.JwtBearer" Version="10.0.16" />
    <PackageVersion Include="Serilog.AspNetCore" Version="10.0.0" />
    <PackageVersion Include="Serilog.Sinks.Console" Version="6.1.1" />
    <PackageVersion Include="Serilog.Sinks.File" Version="7.0.0" />
    <PackageVersion Include="Swashbuckle.AspNetCore" Version="11.0.1" />
    <PackageVersion Include="System.IdentityModel.Tokens.Jwt" Version="8.25.0" />

    <!-- Transitive security pins -->
    <PackageVersion Include="Microsoft.Bcl.Cryptography" Version="10.0.16" />
    <PackageVersion Include="Microsoft.OpenApi" Version="3.11.1" />
    <PackageVersion Include="System.Security.Cryptography.Pkcs" Version="10.0.16" />
    <PackageVersion Include="System.Security.Cryptography.Xml" Version="10.0.16" />

    <!-- UnitTests -->
    <PackageVersion Include="coverlet.collector" Version="10.1.1" />
    <PackageVersion Include="Microsoft.NET.Test.Sdk" Version="18.13.0" />
    <PackageVersion Include="xunit" Version="2.9.3" />
    <PackageVersion Include="xunit.runner.visualstudio" Version="3.1.0" />
  </ItemGroup>
</Project>
'@
Set-Content -Path 'Directory.Packages.props' -Value $directoryPackagesProps -Encoding UTF8

# 2. Root solution
$slnFile = "$solutionName.sln"
if (-not (Test-Path $slnFile)) {
    Invoke-DotNet -Arguments @('new', 'sln', '-n', $solutionName, '--format', 'sln')
}

# 3. Scaffold projects idempotently
if (-not (Test-Path $domainProj)) {
    Invoke-DotNet -Arguments @('new', 'classlib', '-n', "$solutionName.Domain", '-o', "src/$solutionName.Domain", '-f', $targetFramework)
}
if (-not (Test-Path $applicationProj)) {
    Invoke-DotNet -Arguments @('new', 'classlib', '-n', "$solutionName.Application", '-o', "src/$solutionName.Application", '-f', $targetFramework)
}
if (-not (Test-Path $infrastructureProj)) {
    Invoke-DotNet -Arguments @('new', 'classlib', '-n', "$solutionName.Infrastructure", '-o', "src/$solutionName.Infrastructure", '-f', $targetFramework)
}
if (-not (Test-Path $webApiProj)) {
    Invoke-DotNet -Arguments @('new', 'webapi', '--use-controllers', '--no-openapi', '-n', "$solutionName.WebApi", '-o', "src/$solutionName.WebApi", '-f', $targetFramework)
}
if (-not (Test-Path $unitTestsProj)) {
    Invoke-DotNet -Arguments @('new', 'xunit', '-n', "$solutionName.UnitTests", '-o', "tests/$solutionName.UnitTests", '-f', $targetFramework)
}

# 4. Wire project-to-project references per Clean Architecture layer hierarchy
Invoke-DotNet -Arguments @('add', $applicationProj, 'reference', $domainProj)
Invoke-DotNet -Arguments @('add', $infrastructureProj, 'reference', $applicationProj, $domainProj)
Invoke-DotNet -Arguments @('add', $webApiProj, 'reference', $applicationProj, $infrastructureProj)
Invoke-DotNet -Arguments @('add', $unitTestsProj, 'reference', $applicationProj, $domainProj)

# 5. Add InternalsVisibleTo in Domain.csproj for Hybrid Dapper rehydration
[xml]$domainXml = Get-Content -Path $domainProj
$hasInternalsVisibleTo = $false
foreach ($itemGroup in $domainXml.Project.ItemGroup) {
    if ($itemGroup.InternalsVisibleTo | Where-Object { $_.Include -eq "$solutionName.Infrastructure" }) {
        $hasInternalsVisibleTo = $true
        break
    }
}
if (-not $hasInternalsVisibleTo) {
    $ig = $domainXml.CreateElement('ItemGroup')
    $ivt = $domainXml.CreateElement('InternalsVisibleTo')
    $ivt.SetAttribute('Include', "$solutionName.Infrastructure")
    $null = $ig.AppendChild($ivt)
    $null = $domainXml.Project.AppendChild($ig)
    $domainXml.Save((Resolve-Path $domainProj).Path)
}

# 6. Add centrally managed NuGet packages (versionless in .csproj)
Invoke-DotNet -Arguments @('add', $applicationProj, 'package', 'FluentValidation.DependencyInjectionExtensions', '--no-restore')

Invoke-DotNet -Arguments @('add', $infrastructureProj, 'package', 'Microsoft.EntityFrameworkCore.SqlServer', '--no-restore')
Invoke-DotNet -Arguments @('add', $infrastructureProj, 'package', 'Microsoft.EntityFrameworkCore.Tools', '--no-restore')
Invoke-DotNet -Arguments @('add', $infrastructureProj, 'package', 'Microsoft.EntityFrameworkCore.Design', '--no-restore')
Invoke-DotNet -Arguments @('add', $infrastructureProj, 'package', 'Dapper', '--no-restore')
Invoke-DotNet -Arguments @('add', $infrastructureProj, 'package', 'Microsoft.Data.SqlClient', '--no-restore')
Invoke-DotNet -Arguments @('add', $infrastructureProj, 'package', 'Microsoft.Extensions.Options.ConfigurationExtensions', '--no-restore')

Invoke-DotNet -Arguments @('add', $webApiProj, 'package', 'Swashbuckle.AspNetCore', '--no-restore')
Invoke-DotNet -Arguments @('add', $webApiProj, 'package', 'Serilog.AspNetCore', '--no-restore')
Invoke-DotNet -Arguments @('add', $webApiProj, 'package', 'Serilog.Sinks.Console', '--no-restore')
Invoke-DotNet -Arguments @('add', $webApiProj, 'package', 'Serilog.Sinks.File', '--no-restore')
Invoke-DotNet -Arguments @('add', $webApiProj, 'package', 'Microsoft.AspNetCore.Authentication.JwtBearer', '--no-restore')
Invoke-DotNet -Arguments @('add', $webApiProj, 'package', 'System.IdentityModel.Tokens.Jwt', '--no-restore')
Invoke-DotNet -Arguments @('add', $webApiProj, 'package', 'Microsoft.EntityFrameworkCore.Design', '--no-restore')

# Ensure PrivateAssets="all" on WebApi's Microsoft.EntityFrameworkCore.Design reference
[xml]$webApiXml = Get-Content -Path $webApiProj
foreach ($itemGroup in $webApiXml.Project.ItemGroup) {
    foreach ($pkgRef in $itemGroup.PackageReference) {
        if ($pkgRef.Include -eq 'Microsoft.EntityFrameworkCore.Design') {
            $pkgRef.SetAttribute('PrivateAssets', 'all')
        }
    }
}
$webApiXml.Save((Resolve-Path $webApiProj).Path)

Invoke-DotNet -Arguments @('add', $unitTestsProj, 'package', 'xunit', '--no-restore')
Invoke-DotNet -Arguments @('add', $unitTestsProj, 'package', 'xunit.runner.visualstudio', '--no-restore')
Invoke-DotNet -Arguments @('add', $unitTestsProj, 'package', 'Microsoft.NET.Test.Sdk', '--no-restore')
Invoke-DotNet -Arguments @('add', $unitTestsProj, 'package', 'coverlet.collector', '--no-restore')

# 7. Register projects in .sln under logical folders (src, tests)
$existingSlnProjects = & dotnet sln $slnFile list 2>$null
$srcProjects = @($domainProj, $applicationProj, $infrastructureProj, $webApiProj)
foreach ($proj in $srcProjects) {
    $normalized = $proj -replace '/', '\'
    if ($existingSlnProjects -notcontains $normalized -and $existingSlnProjects -notcontains $proj) {
        Invoke-DotNet -Arguments @('sln', $slnFile, 'add', $proj, '--solution-folder', 'src')
    }
}
$normalizedTest = $unitTestsProj -replace '/', '\'
if ($existingSlnProjects -notcontains $normalizedTest -and $existingSlnProjects -notcontains $unitTestsProj) {
    Invoke-DotNet -Arguments @('sln', $slnFile, 'add', $unitTestsProj, '--solution-folder', 'tests')
}

# 8. Delete auto-generated boilerplate files
$boilerplateFiles = @(
    "src/$solutionName.Domain/Class1.cs",
    "src/$solutionName.Application/Class1.cs",
    "src/$solutionName.Infrastructure/Class1.cs",
    "src/$solutionName.WebApi/WeatherForecast.cs",
    "src/$solutionName.WebApi/Controllers/WeatherForecastController.cs",
    "tests/$solutionName.UnitTests/UnitTest1.cs"
)
foreach ($file in $boilerplateFiles) {
    if (Test-Path $file) {
        Remove-Item -Path $file -Force
        Write-Host "Removed boilerplate: $file" -ForegroundColor DarkGray
    }
}

Write-Host ''
Write-Host "Successfully scaffolded $solutionName!" -ForegroundColor Green
Write-Host 'Projects:' -ForegroundColor Yellow
Write-Host "  - $domainProj" -ForegroundColor White
Write-Host "  - $applicationProj" -ForegroundColor White
Write-Host "  - $infrastructureProj" -ForegroundColor White
Write-Host "  - $webApiProj" -ForegroundColor White
Write-Host "  - $unitTestsProj" -ForegroundColor White
