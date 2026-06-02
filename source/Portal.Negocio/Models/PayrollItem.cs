using System.ComponentModel.DataAnnotations;

namespace Portal.Negocio.Models;

public sealed class PayrollItem
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }
    public Employee? Employee { get; set; }

    [Required, MaxLength(7)]
    public string Period { get; set; } = DateTime.Today.ToString("yyyy-MM");

    public decimal GrossSalary { get; set; }

    public decimal Deductions { get; set; }

    public decimal Bonuses { get; set; }

    public PayrollStatus Status { get; set; } = PayrollStatus.Draft;

    public decimal NetSalary => GrossSalary + Bonuses - Deductions;
}

public enum PayrollStatus
{
    Draft = 1,
    Reviewed = 2,
    Paid = 3
}
