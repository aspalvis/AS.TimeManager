namespace AS.TimeManager.Api.Models;
using System.ComponentModel.DataAnnotations;

public abstract class BaseEntity<TId>
{
    [Key]
    public TId Id { get; set; } = default!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public abstract class BaseEntity : BaseEntity<int>
{
}