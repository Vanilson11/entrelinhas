using BetweenTheLines.Communication.Requests;

namespace BetweenTheLines.Application.UseCases.ReadingSheets.Update;
public interface IUpdateReadingSheetUseCase
{
    Task Execute(RequestReadingSheetJson request, long id);
}
