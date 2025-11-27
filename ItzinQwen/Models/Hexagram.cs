using System.ComponentModel.DataAnnotations;

namespace ItzinQwen.Models;

public class Hexagram
{
    [Key]
    public int HexagramId { get; set; }

    [Required]
    public int Number { get; set; }  // 1-64

    public string ChineseName { get; set; } = string.Empty;

    public string Pinyin { get; set; } = string.Empty;

    public string EnglishName { get; set; } = string.Empty;

    public string RussianName { get; set; } = string.Empty;

    public string BinarySequence { get; set; } = string.Empty;  // e.g., "111000"

    public string JudgmentEN { get; set; } = string.Empty;

    public string JudgmentRU { get; set; } = string.Empty;

    public string ImageEN { get; set; } = string.Empty;

    public string ImageRU { get; set; } = string.Empty;

    public string TrigramAbove { get; set; } = string.Empty;

    public string TrigramBelow { get; set; } = string.Empty;

    public string SourceAttributionEN { get; set; } = string.Empty;

    public string SourceAttributionRU { get; set; } = string.Empty;

    // Navigation properties
    public virtual ICollection<HexagramLine> Lines { get; set; } = new List<HexagramLine>();
    public virtual ICollection<Consultation> PrimaryConsultations { get; set; } = new List<Consultation>();
    public virtual ICollection<Consultation> RelatingConsultations { get; set; } = new List<Consultation>();
}