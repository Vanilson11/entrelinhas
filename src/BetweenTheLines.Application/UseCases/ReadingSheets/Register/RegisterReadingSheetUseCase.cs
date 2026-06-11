using AutoMapper;
using BetweenTheLines.Communication.Requests;
using BetweenTheLines.Communication.Responses;
using BetweenTheLines.Domain.Entities;
using BetweenTheLines.Domain.Repositories;
using BetweenTheLines.Domain.Services.LoggedUser;
using BetweenTheLines.Exception.ExceptionBase;

namespace BetweenTheLines.Application.UseCases.ReadingSheets.Register;
public class RegisterReadingSheetUseCase : IRegisterReadingSheetUseCase
{
    private readonly ILoggedUser _loggedUser;
    private readonly IReadingSheetWriteOnlyRepository _repository;
    private readonly IUnitOffWork _unitOffWork;
    private readonly IMapper _mapper;

    public RegisterReadingSheetUseCase(
        IReadingSheetWriteOnlyRepository repository, 
        IUnitOffWork unitOffWork, 
        IMapper mapper,
        ILoggedUser loggedUser)
    {
        _loggedUser = loggedUser;
        _repository = repository;
        _unitOffWork = unitOffWork;
        _mapper = mapper;
    }
    public async Task<ResponseRegisterReadingSheetJson> Execute(RequestReadingSheetJson request)
    {
        var loggedUser = await _loggedUser.Get();

        Validate(request);

        var readingSheet = _mapper.Map<ReadingSheet>(request);

        readingSheet.UserId = loggedUser.Id;

        await _repository.Add(readingSheet);

        await _unitOffWork.Commit();

        return _mapper.Map<ResponseRegisterReadingSheetJson>(readingSheet);
    }

    private void Validate(RequestReadingSheetJson request)
    {
        var validator = new ReadingSheetUseCaseValidator();
        var result = validator.Validate(request);

        if (result.IsValid is false)
        {
            var errorMessages = result.Errors.Select(erro => erro.ErrorMessage).ToList();

            throw new ErrorOnValidationException(errorMessages);
        }
    }
}
