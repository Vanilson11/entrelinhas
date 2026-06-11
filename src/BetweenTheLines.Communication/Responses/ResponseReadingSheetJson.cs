using BetweenTheLines.Communication.Enums;

namespace BetweenTheLines.Communication.Responses;
public class ResponseReadingSheetJson
{
    public long Id { get; set; }
    public string Title_book { get; set; } = string.Empty;
    public string Author_book { get; set; } = string.Empty;
    public int Num_pag { get; set; }
    public string Gender { get; set; } = string.Empty;
    public string Publisher { get; set; } = string.Empty;
    public DateTime Date_start { get; set; }
    public DateTime Date_end { get; set; }
    public string? Review { get; set; }
    public Rating Rating { get; set; }
}
