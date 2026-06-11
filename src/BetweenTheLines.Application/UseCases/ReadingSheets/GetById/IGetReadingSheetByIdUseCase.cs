using BetweenTheLines.Communication.Responses;
using BetweenTheLines.Domain.Entities;

namespace BetweenTheLines.Application.UseCases.ReadingSheets.GetById;
public interface IGetReadingSheetByIdUseCase
{
    Task<ResponseReadingSheetJson> Execute(long id);
}
