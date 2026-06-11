using AutoMapper;
using BetweenTheLines.Communication.Requests;
using BetweenTheLines.Communication.Responses;
using BetweenTheLines.Domain.Repositories;
using BetweenTheLines.Domain.Services.LoggedUser;
using BetweenTheLines.Exception;
using BetweenTheLines.Exception.ExceptionBase;

namespace BetweenTheLines.Application.UseCases.ReadingSheets.Update;
public class UpdateReadingSheetUseCase : IUpdateReadingSheetUseCase
{
    private readonly ILoggedUser _loggedUser;
    private readonly IReadingSheetUpdateOnlyRepository _repository;
    private readonly IUnitOffWork _unitOffWork;
    private readonly IMapper _mapper;

    public UpdateReadingSheetUseCase(
        ILoggedUser loggedUser,
        IReadingSheetUpdateOnlyRepository repository, 
        IUnitOffWork unitOffWork, 
        IMapper mapper)
    {
        _loggedUser = loggedUser;
        _repository = repository;
        _unitOffWork = unitOffWork;
        _mapper = mapper;
    }
    public async Task Execute(RequestReadingSheetJson request, long id)
    {
        var loggedUser = await _loggedUser.Get();

        Validate(request);

        var readingSheet = await _repository.GetById(loggedUser, id);

        if (readingSheet is null) throw new NotFoundException(ResourceErrorMessages.READING_SHEET_NOT_FOUND);

        _mapper.Map(request, readingSheet);

        _repository.Update(readingSheet);

        await _unitOffWork.Commit();
    }

    private void Validate(RequestReadingSheetJson request)
    {
        var validator = new ReadingSheetUseCaseValidator();
        var result = validator.Validate(request);

        if(result.IsValid is false)
        {
            var errorMessages = result.Errors.Select(erro => erro.ErrorMessage).ToList();
            var errorResponse = new ResponseErrorMessagesJson(errorMessages);

            throw new ErrorOnValidationException(errorMessages);
        }
    }
}
