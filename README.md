# CatalogPortal

<p>
  <img src="https://github.com/aliimertcesur/catalogportal/actions/workflows/ci.yml/badge.svg?branch=main" alt=".NET CI" />
  <img src="https://img.shields.io/badge/C%23-.NET_Minimal_API-512BD4?logo=dotnet&logoColor=white" alt="C# .NET" />
  <img src="https://img.shields.io/badge/Database-SQLite-003B57?logo=sqlite&logoColor=white" alt="SQLite" />
  <img src="https://img.shields.io/badge/License-MIT-green.svg" alt="MIT License" />
</p>

**CatalogPortal** is an **enterprise software/service catalog and IT department staff directory portal** built with **C#**, **ASP.NET Core Minimal API**, **SQLite (`Microsoft.Data.Sqlite`)**, and **xUnit**.

## Portal Console & REST API Preview

| Enterprise Service Catalog & IT Directory | ASP.NET Core Minimal API Explorer |
| :---: | :---: |
| <img src="docs/screenshots/console.png" width="440" alt="CatalogPortal Console" /> | <img src="docs/screenshots/explorer.png" width="440" alt="Minimal API Explorer" /> |

## Key Engineering Highlights

- **ASP.NET Core Minimal API & Immutable C# `record` Domain**: Clean separation between domain contracts (`StaffMember`, `CatalogServiceItem`, `PortalSummary`), SQLite persistence, and stateless REST endpoints (`/api/summary`, `/api/catalog`, `/api/staff`, `/api/health`).
- **Parameterized Relational `SQLite` Layer**: Normalized `staff_members` and `service_catalog` tables supporting SQL-injection-safe multi-criteria filtering (division, department, keyword) and atomic `ON CONFLICT DO UPDATE` upserts.
- **Executive SLA & Run-Rate Aggregation**: Real-time calculation of active headcount, department distribution, monthly service run-rate (`USD`), and average SLA compliance (`99.92%`).
- **Automated Quality Gate**: Verified on every push and pull request via **`xUnit` integration tests** against isolated temporary SQLite databases on Ubuntu `.NET` GitHub Actions CI.

## Quick Start

    dotnet restore
    dotnet test tests/CatalogPortal.Tests/CatalogPortal.Tests.csproj --configuration Release
    cd src/CatalogPortal.Api && dotnet run --urls "http://127.0.0.1:5180"

Open `http://127.0.0.1:5180` for the Portal Console or `http://127.0.0.1:5180/explorer.html` for the live REST API Explorer.

## License

Released under the [MIT License](LICENSE).
