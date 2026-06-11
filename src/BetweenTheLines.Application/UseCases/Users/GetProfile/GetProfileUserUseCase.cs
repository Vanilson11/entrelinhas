using AutoMapper;
using BetweenTheLines.Communication.Responses;
using BetweenTheLines.Domain.Repositories;
using BetweenTheLines.Domain.Services.LoggedUser;

namespace BetweenTheLines.Application.UseCases.Users.GetProfile;

public class GetProfileUserUseCase : IGetProfileUserUseCase
{
    private readonly ILoggedUser _loggedUser;
    private readonly IReadOnlyUsersRepository _readOnlyUsersRepository;
    private readonly IMapper _mapper;

    public GetProfileUserUseCase(
        ILoggedUser loggedUser,
        IReadOnlyUsersRepository readOnlyUsersRepository,
        IMapper mapper
        )
    {
        _loggedUser = loggedUser;
        _readOnlyUsersRepository = readOnlyUsersRepository;
        _mapper = mapper;
    }
    public async Task<ResponseUserProfileJson> Execute()
    {
        var loggedUser = await _loggedUser.Get();

        var user = await _readOnlyUsersRepository.GetById(loggedUser.Id);

        return _mapper.Map<ResponseUserProfileJson>(user);
    }
}
