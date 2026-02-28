namespace BadgeSystem.API.Models.Entities;

public class UserSite
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int SiteId { get; set; }
    public bool IsPrimary { get; set; } = false;
    public DateTime EffectiveFrom { get; set; }
    public DateTime? EffectiveTo { get; set; }

    // Navigation properties
    public User User { get; set; } = null!;
    public Site Site { get; set; } = null!;
}
