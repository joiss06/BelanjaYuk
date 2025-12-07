namespace BelanjaYuk.Api.Models;
public abstract class AuditableEntity {
    public DateTime DateIn { get; set; } = default!;
    public string? UserIn { get; set; }
    public DateTime? DateUp { get; set; }
    public string? UserUp { get; set; }
    public bool IsActive { get; set; } = true;
}