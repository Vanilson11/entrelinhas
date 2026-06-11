using BetweenTheLines.Communication.Responses;

namespace BetweenTheLines.Application.UseCases.ReadingSheets.GetBooksReadByMont;
public interface IGetBooksReadByMontUseCase
{
    Task<ResponseReadingSheetsJson> Execute(DateOnly month);
}
