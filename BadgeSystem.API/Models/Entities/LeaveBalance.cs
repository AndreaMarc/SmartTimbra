namespace BadgeSystem.API.Models.Entities;

/// <summary>
/// Leave Balance - Saldo ferie e permessi per dipendente per anno
/// </summary>
public class LeaveBalance
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int Year { get; set; }

    // Ferie
    public decimal VacationDaysTotal { get; set; } = 26; // Giorni ferie totali anno

    public decimal VacationDaysUsed { get; set; } = 0;

    public decimal VacationDaysRemaining => VacationDaysTotal - VacationDaysUsed;

    public decimal VacationDaysPending { get; set; } = 0; // In attesa approvazione

    // Ferie anno precedente (arretrate)
    public decimal VacationDaysPreviousYear { get; set; } = 0;

    public decimal VacationDaysPreviousYearUsed { get; set; } = 0;

    // ROL (Riduzione Orario Lavoro)
    public decimal ROLHoursTotal { get; set; } = 0;

    public decimal ROLHoursUsed { get; set; } = 0;

    public decimal ROLHoursRemaining => ROLHoursTotal - ROLHoursUsed;

    public decimal ROLHoursPending { get; set; } = 0;

    // Permessi retribuiti
    public decimal PermitHoursTotal { get; set; } = 0; // Ex-festività convertite in ore

    public decimal PermitHoursUsed { get; set; } = 0;

    public decimal PermitHoursRemaining => PermitHoursTotal - PermitHoursUsed;

    public decimal PermitHoursPending { get; set; } = 0;

    // Banca ore (straordinari accumulati)
    public decimal OvertimeHoursAccumulated { get; set; } = 0;

    public decimal OvertimeHoursUsed { get; set; } = 0;

    public decimal OvertimeHoursRemaining => OvertimeHoursAccumulated - OvertimeHoursUsed;

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public virtual User User { get; set; } = null!;
}
