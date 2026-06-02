using System.ComponentModel.DataAnnotations;

namespace Portal.Negocio.Models;

public sealed class Position
{
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(80)]
    public string Level { get; set; } = string.Empty;

    public decimal BaseSalary { get; set; }

    public bool IsActive { get; set; } = true;

    public List<Employee> Employees { get; set; } = [];
}
