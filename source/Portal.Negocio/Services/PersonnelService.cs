using Portal.Negocio.Data;
using Portal.Negocio.Models;
using Microsoft.EntityFrameworkCore;

namespace Portal.Negocio.Services;

public sealed class PersonnelService(IDbContextFactory<PersonnelDbContext> dbFactory)
{
    public async Task<PersonnelSummary> GetSummaryAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var currentPeriod = DateTime.Today.ToString("yyyy-MM");

        var employees = await db.Employees.CountAsync();
        var activeEmployees = await db.Employees.CountAsync(employee => employee.Status == EmploymentStatus.Active);
        var pendingAbsences = await db.Absences.CountAsync(absence => absence.Status == ApprovalStatus.Pending);
        var monthlyPayroll = await db.PayrollItems
            .Where(payroll => payroll.Period == currentPeriod)
            .Select(payroll => payroll.GrossSalary + payroll.Bonuses - payroll.Deductions)
            .DefaultIfEmpty()
            .SumAsync();

        return new PersonnelSummary(employees, activeEmployees, pendingAbsences, monthlyPayroll);
    }

    public async Task<List<Employee>> GetEmployeesAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Employees
            .Include(employee => employee.Department)
            .Include(employee => employee.Position)
            .OrderBy(employee => employee.LastName)
            .ThenBy(employee => employee.FirstName)
            .ToListAsync();
    }

    public async Task<Employee?> GetEmployeeAsync(int id)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Employees.AsNoTracking().FirstOrDefaultAsync(employee => employee.Id == id);
    }

    public async Task SaveEmployeeAsync(Employee employee)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        if (employee.Id == 0)
        {
            db.Employees.Add(employee);
        }
        else
        {
            db.Employees.Update(employee);
        }

        await db.SaveChangesAsync();
    }

    public async Task DeleteEmployeeAsync(int id)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var employee = await db.Employees.FindAsync(id);
        if (employee is null)
        {
            return;
        }

        db.Employees.Remove(employee);
        await db.SaveChangesAsync();
    }

    public async Task<List<Department>> GetDepartmentsAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Departments
            .Include(department => department.Employees)
            .OrderBy(department => department.Name)
            .ToListAsync();
    }

    public async Task SaveDepartmentAsync(Department department)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        db.Update(department);
        await db.SaveChangesAsync();
    }

    public async Task<List<Position>> GetPositionsAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Positions.OrderBy(position => position.Title).ToListAsync();
    }

    public async Task SavePositionAsync(Position position)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        db.Update(position);
        await db.SaveChangesAsync();
    }

    public async Task<List<Absence>> GetAbsencesAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Absences
            .Include(absence => absence.Employee)
            .OrderByDescending(absence => absence.StartDate)
            .ToListAsync();
    }

    public async Task SaveAbsenceAsync(Absence absence)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        db.Update(absence);
        await db.SaveChangesAsync();
    }

    public async Task<List<PayrollItem>> GetPayrollItemsAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.PayrollItems
            .Include(payroll => payroll.Employee)
            .ThenInclude(employee => employee!.Department)
            .OrderByDescending(payroll => payroll.Period)
            .ThenBy(payroll => payroll.Employee!.LastName)
            .ToListAsync();
    }

    public async Task SavePayrollItemAsync(PayrollItem item)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        db.Update(item);
        await db.SaveChangesAsync();
    }

    public async Task DeletePayrollItemAsync(int id)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var item = await db.PayrollItems.FindAsync(id);
        if (item is null)
        {
            return;
        }

        db.PayrollItems.Remove(item);
        await db.SaveChangesAsync();
    }
}

public sealed record PersonnelSummary(
    int TotalEmployees,
    int ActiveEmployees,
    int PendingAbsences,
    decimal MonthlyPayroll);
