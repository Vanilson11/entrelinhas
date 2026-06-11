
using BetweenTheLines.Domain.Repositories;
using BetweenTheLines.Domain.Services.LoggedUser;
using BetweenTheLines.Exception;
using BetweenTheLines.Exception.ExceptionBase;

namespace BetweenTheLines.Application.UseCases.ReadingSheets.Delete;
public class DeleteReadingSheetUseCase : IDeleteReadingSheetUseCase
{
    private readonly ILoggedUser _loggedUser;
    private readonly IReadingSheetWriteOnlyRepository _repositoryWriteOnly;
    private readonly IReadingSheetReadOnlyRepository _repositoryReadOnly;
    private readonly IUnitOffWork _unitOffWork;

    public DeleteReadingSheetUseCase(
        ILoggedUser loggedUser,
        IReadingSheetWriteOnlyRepository repository,
        IReadingSheetReadOnlyRepository repositoryReadOnly,
        IUnitOffWork unitOffWork
        )
    {
        _loggedUser = loggedUser;
        _repositoryWriteOnly = repository;
        _repositoryReadOnly = repositoryReadOnly;
        _unitOffWork = unitOffWork;
    }
    public async Task Execute(long id)
    {
        var loggedUser = await _loggedUser.Get();

        var readingSheet = await _repositoryReadOnly.GetById(loggedUser, id);

        if (readingSheet is null) throw new NotFoundException(ResourceErrorMessages.READING_SHEET_NOT_FOUND);

        await _repositoryWriteOnly.Delete(readingSheet.Id);

        await _unitOffWork.Commit();
    }
}
