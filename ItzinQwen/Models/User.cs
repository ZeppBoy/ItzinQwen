using System.ComponentModel.DataAnnotations;

namespace ItzinQwen.Models;

public class User
{
    [Key]
    public Guid UserId { get; set; }
    
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    
    public string PasswordHash { get; set; } = string.Empty;
    
    public string FirstName { get; set; } = string.Empty;
    
    public string LastName { get; set; } = string.Empty;
    
    public string PreferredLanguage { get; set; } = "en";  // "en" or "ru"
    
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    
    public DateTime? LastLoginDate { get; set; }
    
    public bool IsEmailVerified { get; set; } = false;
    
    public string TimeZone { get; set; } = string.Empty;
    
    // Navigation properties
    public virtual ICollection<Consultation> Consultations { get; set; } = new List<Consultation>();
}