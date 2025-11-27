namespace ItzinQwen.DTOs;

public class CreateConsultationDto
{
    public string? Question { get; set; }
    public int PrimaryHexagramId { get; set; }
    public int? RelatingHexagramId { get; set; }
    public string ChangingLines { get; set; } = string.Empty;
    public string CoinTossResults { get; set; } = string.Empty;
    public string? UserNotes { get; set; }
}