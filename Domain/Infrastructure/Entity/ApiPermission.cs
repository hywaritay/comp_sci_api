using System.ComponentModel.DataAnnotations;

namespace CompSci.Domain.Infrastructure.Entity;

public class ApiPermission : BaseEntity
{
    public int? Id { get; set; }
    
    [MaxLength(300)]
    public string? Name { get; set; }
}