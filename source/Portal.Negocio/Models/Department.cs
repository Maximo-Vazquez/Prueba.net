using System.ComponentModel.DataAnnotations;

namespace Portal.Negocio.Models;

public sealed class Department
{
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(300)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(120)]
    public string ManagerName { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public List<Employee> Employees { get; set; } = [];
}
