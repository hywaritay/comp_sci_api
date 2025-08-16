using System.ComponentModel.DataAnnotations;

namespace CompSci.Domain.Infrastructure.Entity;

public class AlertNotif:BaseEntity
{
    [Key] public int? Id { get; set; }
    
    [MaxLength(50)]
    public string? Phone { get; set; }
    
    [MaxLength(300)]
    public string? EmailSubject { get; set; }
    
    [MaxLength(300)]
    public string? EmailTo { get; set; }
    
    [MaxLength(300)]
    public string? EmailCc { get; set; }
    
    [MaxLength(300)]
    public string? EmailBcc { get; set; }
    
    [MaxLength(3000)]
    public string? EmailBody { get; set; }
    
    public bool? TransmitEmail { get; set; }
    public ApiUser? FkUser { get; set; }
}