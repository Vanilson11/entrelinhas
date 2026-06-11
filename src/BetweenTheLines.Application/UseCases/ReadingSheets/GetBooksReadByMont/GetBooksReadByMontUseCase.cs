using AutoMapper;
using BetweenTheLines.Communication.Responses;
using BetweenTheLines.Domain.Repositories;
using BetweenTheLines.Domain.Services.LoggedUser;

namespace BetweenTheLines.Application.UseCases.ReadingSheets.GetBooksReadByMont;
public class GetBooksReadByMontUseCase : IGetBooksReadByMontUseCase
{
    private readonly ILoggedUser _loggedUser;
    private readonly IReadingSheetReadOnlyRepository _repository;
    private readonly IMapper _mapper;

    public GetBooksReadByMontUseCase(ILoggedUser loggedUser, IReadingSheetReadOnlyRepository repository, IMapper mapper)
    {
        _loggedUser = loggedUser;
        _repository = repository;
        _mapper = mapper;
    }
    public async Task<ResponseReadingSheetsJson> Execute(DateOnly month)
    {
        var loggedUser = await _loggedUser.Get();

        var result = await _repository.FilterReadBooksByMonth(loggedUser, month);

        if(result.Count == 0)
            return new ResponseReadingSheetsJson();

        return new ResponseReadingSheetsJson()
        {
            ReadingSheets = _mapper.Map<List<ResponseShortReadingSheetsJson>>(result)
        };
    }
}
