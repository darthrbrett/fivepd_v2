using System.Data;
using Dapper;
using FivePD.Server.Database.Migrations;

namespace FivePD.Server.Database.Migrations;


/// <summary>
/// Seeds the standard FivePD departments on installations that do not have any departments.
/// Existing server departments are never overwritten or duplicated.
/// </summary>
public class SeedDefaultDepartments20261130 : IMigration
{
    public string Id => "20261130";
    public string Description => "Seed default FivePD departments when no departments exist";

    public void Up(IDbConnection connection)
    {
        var existingDepartments = connection.ExecuteScalar<int>(
            "SELECT COUNT(*) FROM departments");

        // Preserve existing server configuration. Only seed a completely empty installation.
        if (existingDepartments > 0)
        {
            return;
        }

        var departments = new[]
        {
            new { Name = "Los Santos Police Department", Callsign = "LSPD" },
            new { Name = "Blaine County Sheriff's Office", Callsign = "BCSO" },
            new { Name = "San Andreas Highway Patrol", Callsign = "SAHP" },
            new { Name = "San Andreas State Police", Callsign = "SASP" },
            new { Name = "San Andreas Fire & Rescue", Callsign = "SAFR" },
        };

        foreach (var department in departments)
        {
            connection.Execute(
                @"INSERT INTO departments (Name, Callsign, CallsignFormat, MaxUsers)
                  VALUES (@Name, @Callsign, @CallsignFormat, @MaxUsers)",
                new
                {
                    department.Name,
                    department.Callsign,
                    CallsignFormat = "[]",
                    MaxUsers = 0,
                });
        }
    }

    /// <summary>
    /// Intentionally leaves seeded departments in place during rollback so server-owned
    /// departments and any members added after installation are not accidentally deleted.
    /// </summary>
    public void Down(IDbConnection connection)
    {
        // Keep seeded departments: they may now contain server-owned edits or membership.
    }
}
