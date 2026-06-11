namespace BetweenTheLines.Communication.Responses;
public class ResponseErrorMessagesJson
{
    public List<string> ErrorMessages { get; set; }

    public ResponseErrorMessagesJson(List<string> errorMessages)
    {
        ErrorMessages = errorMessages;
    }

    public ResponseErrorMessagesJson(string errorMessage)
    {
        ErrorMessages = [errorMessage];
    }
}
