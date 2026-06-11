using AutoMapper;
using BetweenTheLines.Communication.Responses;
using BetweenTheLines.Domain.Repositories;
using BetweenTheLines.Domain.Services.LoggedUser;
using BetweenTheLines.Exception;
using BetweenTheLines.Exception.ExceptionBase;

namespace BetweenTheLines.Application.UseCases.ReadingSheets.GetById;
public class GetReadingSheetByIdUseCase : IGetReadingSheetByIdUseCase
{
    private readonly ILoggedUser _loggedUser;
    private readonly IReadingSheetReadOnlyRepository _repository;
    private readonly IMapper _mapper;

    public GetReadingSheetByIdUseCase(ILoggedUser loggedUser, IReadingSheetReadOnlyRepository repository, IMapper mapper)
    {
        _loggedUser = loggedUser;
        _repository = repository;
        _mapper = mapper;
    }
    public async Task<ResponseReadingSheetJson> Execute(long id)
    {
        var loggedUser = await _loggedUser.Get();

        var result = await _repository.GetById(loggedUser, id);

        if (result is null) throw new NotFoundException(ResourceErrorMessages.READING_SHEET_NOT_FOUND);

        return _mapper.Map<ResponseReadingSheetJson>(result);
    }
}
