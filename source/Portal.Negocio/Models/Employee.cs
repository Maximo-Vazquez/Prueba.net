using System.ComponentModel.DataAnnotations;

namespace Portal.Negocio.Models;

public sealed class Employee
{
    public int Id { get; set; }

    [Required, MaxLength(80)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string LastName { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(160)]
    public string Email { get; set; } = string.Empty;

    [Phone, MaxLength(40)]
    public string Phone { get; set; } = string.Empty;

    [Required, MaxLength(30)]
    public string DocumentNumber { get; set; } = string.Empty;

    [MaxLength(120)]
    public string Address { get; set; } = string.Empty;

    public DateOnly HireDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    public EmploymentStatus Status { get; set; } = EmploymentStatus.Active;

    public int DepartmentId { get; set; }
    public Department? Department { get; set; }

    public int PositionId { get; set; }
    public Position? Position { get; set; }

    public List<Absence> Absences { get; set; } = [];
    public List<PayrollItem> PayrollItems { get; set; } = [];

    public string FullName => $"{FirstName} {LastName}".Trim();
}

public enum EmploymentStatus
{
    Active = 1,
    OnLeave = 2,
    Suspended = 3,
    Inactive = 4
}
