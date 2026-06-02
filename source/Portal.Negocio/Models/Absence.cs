using System.ComponentModel.DataAnnotations;

namespace Portal.Negocio.Models;

public sealed class Absence
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }
    public Employee? Employee { get; set; }

    public AbsenceType Type { get; set; } = AbsenceType.Vacation;

    public DateOnly StartDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    public DateOnly EndDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [MaxLength(300)]
    public string Reason { get; set; } = string.Empty;

    public ApprovalStatus Status { get; set; } = ApprovalStatus.Pending;

    public int Days => Math.Max(1, EndDate.DayNumber - StartDate.DayNumber + 1);
}

public enum AbsenceType
{
    Vacation = 1,
    SickLeave = 2,
    Personal = 3,
    Study = 4
}

public enum ApprovalStatus
{
    Pending = 1,
    Approved = 2,
    Rejected = 3
}
