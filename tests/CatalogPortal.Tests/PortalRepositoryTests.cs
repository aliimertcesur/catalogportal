using CatalogPortal.Api.Domain;
using CatalogPortal.Api.Persistence;
using Microsoft.Data.Sqlite;
using Xunit;

namespace CatalogPortal.Tests;

public sealed class PortalRepositoryTests : IDisposable
{
    private readonly string _dbPath;
    private readonly SqlitePortalRepository _repo;

    public PortalRepositoryTests()
    {
        _dbPath = Path.Combine(Path.GetTempPath(), $"portal_{Guid.NewGuid():N}.db");
        _repo = new SqlitePortalRepository(_dbPath);
        PortalSeeder.SeedDefaults(_repo);
    }

    [Fact]
    public void SeedDefaults_PopulatesStaffAndCatalog()
    {
        Assert.Equal(4, _repo.GetStaff().Length);
        Assert.Equal(4, _repo.GetCatalog().Length);
    }

    [Fact]
    public void GetStaff_FiltersByDepartmentAndKeyword()
    {
        Assert.Equal("EMP-102", _repo.GetStaff(department: "Software Office").Single().StaffCode);
        Assert.Equal("EMP-101", _repo.GetStaff(query: "architect").Single().StaffCode);
    }

    [Fact]
    public void GetCatalog_FiltersByDivisionAndUpserts()
    {
        Assert.Equal("SVC-DIR-03", _repo.GetCatalog(division: "IT Infrastructure").Single().ServiceCode);
        _repo.UpsertService(new CatalogServiceItem("SVC-API-05", "Telemetry API", "Software Office", "EMP-102", 520.0, 99.9, true));
        Assert.Equal(5, _repo.GetCatalog().Length);
    }

    [Fact]
    public void GetSummary_ComputesAccurateEnterpriseKpis()
    {
        var s = _repo.GetSummary();
        Assert.Equal(4, s.TotalStaff);
        Assert.Equal(4280.00, s.MonthlyRunRateUsd);
        Assert.Equal(4, s.DepartmentCount);
        Assert.True(s.AverageSlaPct >= 99.90);
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        if (File.Exists(_dbPath))
        {
            File.Delete(_dbPath);
        }
    }
}
