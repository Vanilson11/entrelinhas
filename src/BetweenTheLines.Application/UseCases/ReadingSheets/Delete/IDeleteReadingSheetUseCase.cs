namespace BetweenTheLines.Application.UseCases.ReadingSheets.Delete;
public interface IDeleteReadingSheetUseCase
{
    Task Execute(long id);
}
