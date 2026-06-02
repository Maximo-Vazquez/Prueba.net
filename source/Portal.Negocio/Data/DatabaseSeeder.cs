using Portal.Negocio.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Portal.Negocio.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var factory = services.GetRequiredService<IDbContextFactory<PersonnelDbContext>>();
        await using var db = await factory.CreateDbContextAsync();

        await db.Database.EnsureCreatedAsync();

        if (await db.Departments.AnyAsync())
        {
            return;
        }

        var departments = new List<Department>
        {
            new() { Name = "Recursos Humanos", Description = "Administracion de personas y cultura", ManagerName = "Laura Mendez" },
            new() { Name = "Tecnologia", Description = "Sistemas internos y producto", ManagerName = "Nicolas Arias" },
            new() { Name = "Operaciones", Description = "Procesos diarios y soporte operativo", ManagerName = "Camila Rojas" },
            new() { Name = "Finanzas", Description = "Nomina, presupuestos y control", ManagerName = "Martin Silva" }
        };

        var positions = new List<Position>
        {
            new() { Title = "Analista RRHH", Level = "Semi Senior", BaseSalary = 950000 },
            new() { Title = "Desarrollador .NET", Level = "Senior", BaseSalary = 1800000 },
            new() { Title = "Coordinador Operativo", Level = "Senior", BaseSalary = 1350000 },
            new() { Title = "Analista Contable", Level = "Junior", BaseSalary = 780000 }
        };

        db.Departments.AddRange(departments);
        db.Positions.AddRange(positions);
        await db.SaveChangesAsync();

        var employees = new List<Employee>
        {
            new() { FirstName = "Sofia", LastName = "Herrera", Email = "sofia.herrera@empresa.local", Phone = "+54 11 5555-1001", DocumentNumber = "30111222", DepartmentId = departments[0].Id, PositionId = positions[0].Id, HireDate = new DateOnly(2022, 3, 14), Status = EmploymentStatus.Active },
            new() { FirstName = "Diego", LastName = "Paz", Email = "diego.paz@empresa.local", Phone = "+54 11 5555-1002", DocumentNumber = "28999888", DepartmentId = departments[1].Id, PositionId = positions[1].Id, HireDate = new DateOnly(2021, 8, 2), Status = EmploymentStatus.Active },
            new() { FirstName = "Valentina", LastName = "Lopez", Email = "valentina.lopez@empresa.local", Phone = "+54 11 5555-1003", DocumentNumber = "33444555", DepartmentId = departments[2].Id, PositionId = positions[2].Id, HireDate = new DateOnly(2023, 1, 9), Status = EmploymentStatus.OnLeave },
            new() { FirstName = "Mateo", LastName = "Benitez", Email = "mateo.benitez@empresa.local", Phone = "+54 11 5555-1004", DocumentNumber = "35222111", DepartmentId = departments[3].Id, PositionId = positions[3].Id, HireDate = new DateOnly(2024, 5, 20), Status = EmploymentStatus.Active }
        };

        db.Employees.AddRange(employees);
        await db.SaveChangesAsync();

        db.Absences.AddRange(
            new Absence { EmployeeId = employees[2].Id, Type = AbsenceType.SickLeave, StartDate = DateOnly.FromDateTime(DateTime.Today.AddDays(-3)), EndDate = DateOnly.FromDateTime(DateTime.Today.AddDays(2)), Reason = "Reposo medico", Status = ApprovalStatus.Approved },
            new Absence { EmployeeId = employees[0].Id, Type = AbsenceType.Vacation, StartDate = DateOnly.FromDateTime(DateTime.Today.AddDays(12)), EndDate = DateOnly.FromDateTime(DateTime.Today.AddDays(18)), Reason = "Vacaciones anuales", Status = ApprovalStatus.Pending });

        db.PayrollItems.AddRange(employees.Select(employee => new PayrollItem
        {
            EmployeeId = employee.Id,
            Period = DateTime.Today.ToString("yyyy-MM"),
            GrossSalary = positions.First(position => position.Id == employee.PositionId).BaseSalary,
            Deductions = positions.First(position => position.Id == employee.PositionId).BaseSalary * 0.17m,
            Bonuses = employee.Status == EmploymentStatus.Active ? 50000 : 0,
            Status = PayrollStatus.Reviewed
        }));

        await db.SaveChangesAsync();
    }
}
