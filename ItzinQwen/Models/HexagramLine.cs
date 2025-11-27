using System.ComponentModel.DataAnnotations;

namespace ItzinQwen.Models;

public class HexagramLine
{
    [Key]
    public Guid LineId { get; set; }
    
    public int HexagramId { get; set; }
    
    [Required]
    public int LinePosition { get; set; }  // 1-6
    
    public string LineTextEN { get; set; } = string.Empty;
    
    public string LineTextRU { get; set; } = string.Empty;
    
    // Navigation properties
    public virtual Hexagram? Hexagram { get; set; }
}