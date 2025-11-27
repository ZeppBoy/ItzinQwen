using System.ComponentModel.DataAnnotations;

namespace ItzinQwen.Models;

public class Consultation
{
    [Key]
    public Guid ConsultationId { get; set; }

    public Guid UserId { get; set; }

    public string? Question { get; set; }  // Optional question from user

    public DateTime ConsultationDate { get; set; } = DateTime.UtcNow;

    public int PrimaryHexagramId { get; set; }

    public int? RelatingHexagramId { get; set; }  // Nullable - only if there are changing lines

    public string ChangingLines { get; set; } = string.Empty;  // e.g., "2,5"

    public string? UserNotes { get; set; }

    public string CoinTossResults { get; set; } = string.Empty;  // JSON string of toss results

    // Navigation properties
    public virtual User? User { get; set; }
    public virtual Hexagram? PrimaryHexagram { get; set; }
    public virtual Hexagram? RelatingHexagram { get; set; }
}