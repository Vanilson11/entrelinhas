using BetweenTheLines.Communication.Enums;

namespace BetweenTheLines.Communication.Responses;
public class ResponseShortReadingSheetsJson
{
    public long Id { get; set; }
    public string Title_book { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
    public Rating Rating { get; set; }
}
