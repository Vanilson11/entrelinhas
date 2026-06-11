using AutoMapper;
using BetweenTheLines.Communication.Responses;
using BetweenTheLines.Domain.Repositories;
using BetweenTheLines.Domain.Services.LoggedUser;

namespace BetweenTheLines.Application.UseCases.ReadingSheets.GetAll;
public class GetAllReadingSheetsUseCase : IGetAllReadingSheetsUseCase
{
    private readonly ILoggedUser _loggedUser;
    private readonly IReadingSheetReadOnlyRepository _repository;
    private readonly IMapper _mapper;

    public GetAllReadingSheetsUseCase(ILoggedUser loggedUser, IReadingSheetReadOnlyRepository repository, IMapper mapper)
    {
        _loggedUser = loggedUser;
        _repository = repository;
        _mapper = mapper;
    }
    public async Task<ResponseReadingSheetsJson> Execute()
    {
        var loggedUser = await _loggedUser.Get();

        var result = await _repository.GetAll(loggedUser);

        return new ResponseReadingSheetsJson()
        {
            ReadingSheets = _mapper.Map<List<ResponseShortReadingSheetsJson>>(result)
        };
    }
}
