using System.Collections;
using CatalogPortal.Api.Domain;
using Microsoft.Data.Sqlite;

namespace CatalogPortal.Api.Persistence;

public sealed class SqlitePortalRepository
{
    private readonly string _connStr;

    public SqlitePortalRepository(string dbPath = "catalogportal.db")
    {
        _connStr = $"Data Source={dbPath}";
        InitSchema();
    }

    private SqliteConnection Open()
    {
        var c = new SqliteConnection(_connStr);
        c.Open();
        return c;
    }

    private void InitSchema()
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE IF NOT EXISTS staff_members (
                staff_code TEXT PRIMARY KEY, full_name TEXT NOT NULL,
                department TEXT NOT NULL, role_title TEXT NOT NULL,
                email TEXT NOT NULL, is_active INTEGER NOT NULL);
            CREATE TABLE IF NOT EXISTS service_catalog (
                service_code TEXT PRIMARY KEY, title TEXT NOT NULL,
                division TEXT NOT NULL, owner_staff_code TEXT NOT NULL,
                monthly_cost_usd REAL NOT NULL, sla_target_pct REAL NOT NULL,
                is_active INTEGER NOT NULL);
            """;
        cmd.ExecuteNonQuery();
    }

    public StaffMember UpsertStaff(StaffMember s)
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = """
            INSERT INTO staff_members VALUES ($id, $n, $d, $r, $e, $a)
            ON CONFLICT(staff_code) DO UPDATE SET full_name=excluded.full_name,
                department=excluded.department, role_title=excluded.role_title,
                email=excluded.email, is_active=excluded.is_active;
            """;
        cmd.Parameters.AddWithValue("$id", s.StaffCode);
        cmd.Parameters.AddWithValue("$n", s.FullName);
        cmd.Parameters.AddWithValue("$d", s.Department);
        cmd.Parameters.AddWithValue("$r", s.RoleTitle);
        cmd.Parameters.AddWithValue("$e", s.Email);
        cmd.Parameters.AddWithValue("$a", s.IsActive ? 1 : 0);
        cmd.ExecuteNonQuery();
        return s;
    }

    public CatalogServiceItem UpsertService(CatalogServiceItem item)
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = """
            INSERT INTO service_catalog VALUES ($id, $t, $d, $o, $m, $s, $a)
            ON CONFLICT(service_code) DO UPDATE SET title=excluded.title,
                division=excluded.division, owner_staff_code=excluded.owner_staff_code,
                monthly_cost_usd=excluded.monthly_cost_usd, sla_target_pct=excluded.sla_target_pct,
                is_active=excluded.is_active;
            """;
        cmd.Parameters.AddWithValue("$id", item.ServiceCode);
        cmd.Parameters.AddWithValue("$t", item.Title);
        cmd.Parameters.AddWithValue("$d", item.Division);
        cmd.Parameters.AddWithValue("$o", item.OwnerStaffCode);
        cmd.Parameters.AddWithValue("$m", item.MonthlyCostUsd);
        cmd.Parameters.AddWithValue("$s", item.SlaTargetPct);
        cmd.Parameters.AddWithValue("$a", item.IsActive ? 1 : 0);
        cmd.ExecuteNonQuery();
        return item;
    }

    public StaffMember[] GetStaff(string? department = null, string? query = null)
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = """
            SELECT staff_code, full_name, department, role_title, email, is_active
            FROM staff_members
            WHERE ($d IS NULL OR department = $d)
              AND ($q IS NULL OR lower(full_name) LIKE $q OR lower(role_title) LIKE $q OR lower(staff_code) LIKE $q)
            ORDER BY staff_code ASC;
            """;
        cmd.Parameters.AddWithValue("$d", string.IsNullOrWhiteSpace(department) ? (object)DBNull.Value : department.Trim());
        cmd.Parameters.AddWithValue("$q", string.IsNullOrWhiteSpace(query) ? (object)DBNull.Value : $"%{query.Trim().ToLowerInvariant()}%");
        var list = new ArrayList();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new StaffMember(r.GetString(0), r.GetString(1), r.GetString(2), r.GetString(3), r.GetString(4), r.GetInt32(5) == 1));
        }
        return (StaffMember[])list.ToArray(typeof(StaffMember));
    }

    public CatalogServiceItem[] GetCatalog(string? division = null, string? query = null)
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = """
            SELECT service_code, title, division, owner_staff_code, monthly_cost_usd, sla_target_pct, is_active
            FROM service_catalog
            WHERE ($d IS NULL OR division = $d)
              AND ($q IS NULL OR lower(title) LIKE $q OR lower(service_code) LIKE $q)
            ORDER BY service_code ASC;
            """;
        cmd.Parameters.AddWithValue("$d", string.IsNullOrWhiteSpace(division) ? (object)DBNull.Value : division.Trim());
        cmd.Parameters.AddWithValue("$q", string.IsNullOrWhiteSpace(query) ? (object)DBNull.Value : $"%{query.Trim().ToLowerInvariant()}%");
        var list = new ArrayList();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new CatalogServiceItem(r.GetString(0), r.GetString(1), r.GetString(2), r.GetString(3), r.GetDouble(4), r.GetDouble(5), r.GetInt32(6) == 1));
        }
        return (CatalogServiceItem[])list.ToArray(typeof(CatalogServiceItem));
    }

    public PortalSummary GetSummary()
    {
        var staff = GetStaff();
        var services = GetCatalog();
        var activeSvc = services.Where(s => s.IsActive).ToArray();
        var runRate = Math.Round(activeSvc.Sum(s => s.MonthlyCostUsd), 2);
        var avgSla = activeSvc.Length == 0 ? 0.0 : Math.Round(activeSvc.Average(s => s.SlaTargetPct), 2);
        var depts = staff.Select(s => s.Department).Distinct().Count();
        return new PortalSummary(staff.Length, staff.Count(s => s.IsActive), services.Length, runRate, avgSla, depts);
    }
}
