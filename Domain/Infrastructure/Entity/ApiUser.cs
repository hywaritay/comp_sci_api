using System.ComponentModel.DataAnnotations;

namespace CompSci.Domain.Infrastructure.Entity;

public class ApiUser : BaseEntity
{
    [Key] public int? Id { get; set; }
    
    [MaxLength(1000)]
    public string? ApiKey { get; set; }
    
    [MaxLength(3000)]
    public string? ApiSecret { get; set; }
    public int? ApiTokenMinute { get; set; }
    
    [MaxLength(300)]
    public string? Firstname { get; set; }
    
    [MaxLength(300)]
    public string? Lastname { get; set; }
    
    [MaxLength(300)]
    public string? Email { get; set; }
    
    public DateTime? Lastconnect { get; set; }
    public List<ApiUserPermission>? UserPermissions { get; set; }
}