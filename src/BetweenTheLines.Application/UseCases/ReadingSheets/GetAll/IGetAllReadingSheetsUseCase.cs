using BetweenTheLines.Communication.Responses;

namespace BetweenTheLines.Application.UseCases.ReadingSheets.GetAll;
public interface IGetAllReadingSheetsUseCase
{
    Task<ResponseReadingSheetsJson> Execute();
}
