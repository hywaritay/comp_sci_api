using System.ComponentModel.DataAnnotations;

namespace CompSci.Domain.Infrastructure.Entity;

public class AppConfig: BaseEntity
{
    public int? Id { get; set; }
    [MaxLength(100)]
    public string? Slug { get; set; }
    [MaxLength(3000)]
    public string? Value { get; set; }
    [MaxLength(3000)]
    public string? Message { get; set; }
    
}