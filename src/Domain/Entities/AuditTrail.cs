using System.ComponentModel.DataAnnotations.Schema;
using CleanArchitecture.Blazor.Domain.Common.Entities;
using Microsoft.EntityFrameworkCore.ChangeTracking;

public class AuditTrail : IEntity<int>
{
    public int Id { get; set; }
    public string? UserId { get; set; }

    [NotMapped]
    public ApplicationUser? Owner { get; set; }

    public AuditType AuditType { get; set; }
    public string? TableName { get; set; }
    public DateTime DateTime { get; set; }

    // 🔴 ESTO NO SE MAPEA
    [NotMapped]
    public Dictionary<string, object?>? OldValues { get; set; }

    [NotMapped]
    public Dictionary<string, object?>? NewValues { get; set; }

    [NotMapped]
    public List<string>? AffectedColumns { get; set; }

    [NotMapped]
    public Dictionary<string, object> PrimaryKey { get; set; } = new();

    [NotMapped]
    public List<PropertyEntry> TemporaryProperties { get; } = new();

    [NotMapped]
    public bool HasTemporaryProperties => TemporaryProperties.Any();

    public string? DebugView { get; set; }
    public string? ErrorMessage { get; set; }
}

public enum AuditType
{
    None,
    Create,
    Update,
    Delete
}