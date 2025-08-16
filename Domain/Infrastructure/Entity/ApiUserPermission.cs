using System.ComponentModel.DataAnnotations;

namespace CompSci.Domain.Infrastructure.Entity;

public class ApiUserPermission: BaseEntity
{
    [Key] public int? Id { get; set; }
    
    [MaxLength(300)]
    public string? Name { get; set; }
    public ApiUser? FkUser { get; set; }
    public ApiPermission? FkPermission { get; set; }
}