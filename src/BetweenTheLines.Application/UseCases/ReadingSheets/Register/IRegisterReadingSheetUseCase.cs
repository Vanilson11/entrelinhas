using BetweenTheLines.Communication.Requests;
using BetweenTheLines.Communication.Responses;

namespace BetweenTheLines.Application.UseCases.ReadingSheets.Register;
public interface IRegisterReadingSheetUseCase
{
    Task<ResponseRegisterReadingSheetJson> Execute(RequestReadingSheetJson request);
}
