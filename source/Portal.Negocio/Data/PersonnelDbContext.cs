using Portal.Negocio.Models;
using Microsoft.EntityFrameworkCore;

namespace Portal.Negocio.Data;

public sealed class PersonnelDbContext(DbContextOptions<PersonnelDbContext> options) : DbContext(options)
{
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Position> Positions => Set<Position>();
    public DbSet<Absence> Absences => Set<Absence>();
    public DbSet<PayrollItem> PayrollItems => Set<PayrollItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>()
            .HasIndex(employee => employee.Email)
            .IsUnique();

        modelBuilder.Entity<Employee>()
            .HasIndex(employee => employee.DocumentNumber)
            .IsUnique();

        modelBuilder.Entity<Employee>()
            .HasOne(employee => employee.Department)
            .WithMany(department => department.Employees)
            .HasForeignKey(employee => employee.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Employee>()
            .HasOne(employee => employee.Position)
            .WithMany(position => position.Employees)
            .HasForeignKey(employee => employee.PositionId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Absence>()
            .HasOne(absence => absence.Employee)
            .WithMany(employee => employee.Absences)
            .HasForeignKey(absence => absence.EmployeeId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PayrollItem>()
            .HasOne(payroll => payroll.Employee)
            .WithMany(employee => employee.PayrollItems)
            .HasForeignKey(payroll => payroll.EmployeeId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Position>()
            .Property(position => position.BaseSalary)
            .HasPrecision(12, 2);

        modelBuilder.Entity<PayrollItem>()
            .Property(payroll => payroll.GrossSalary)
            .HasPrecision(12, 2);

        modelBuilder.Entity<PayrollItem>()
            .Property(payroll => payroll.Deductions)
            .HasPrecision(12, 2);

        modelBuilder.Entity<PayrollItem>()
            .Property(payroll => payroll.Bonuses)
            .HasPrecision(12, 2);
    }
}
