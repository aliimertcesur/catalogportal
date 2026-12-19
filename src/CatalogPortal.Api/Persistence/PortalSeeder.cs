using CatalogPortal.Api.Domain;

namespace CatalogPortal.Api.Persistence;

public static class PortalSeeder
{
    public static void SeedDefaults(SqlitePortalRepository repo)
    {
        if (repo.GetStaff().Length > 0)
        {
            return;
        }
        repo.UpsertStaff(new StaffMember("EMP-101", "Deniz Kaya", "Database & APEX", "Principal SQL Architect", "deniz.kaya@portal.local", true));
        repo.UpsertStaff(new StaffMember("EMP-102", "Selin Arslan", "Software Office", "Lead ASP.NET Engineer", "selin.arslan@portal.local", true));
        repo.UpsertStaff(new StaffMember("EMP-103", "Emre Demir", "IT Infrastructure", "Systems & Directory Lead", "emre.demir@portal.local", true));
        repo.UpsertStaff(new StaffMember("EMP-104", "Hakan Polat", "Digital Media", "Content Platform Specialist", "hakan.polat@portal.local", true));

        repo.UpsertService(new CatalogServiceItem("SVC-APEX-01", "Enterprise Product & Service Catalog Engine", "Database & APEX", "EMP-101", 1450.00, 99.95, true));
        repo.UpsertService(new CatalogServiceItem("SVC-WEB-02", "Agency Promotion & Editorial Web Gateway", "Software Office", "EMP-102", 1180.00, 99.90, true));
        repo.UpsertService(new CatalogServiceItem("SVC-DIR-03", "Ministry IT Employee Directory & SSO Portal", "IT Infrastructure", "EMP-103", 890.00, 99.99, true));
        repo.UpsertService(new CatalogServiceItem("SVC-MED-04", "Media Asset Distribution & Archive API", "Digital Media", "EMP-104", 760.00, 99.85, true));
    }
}
