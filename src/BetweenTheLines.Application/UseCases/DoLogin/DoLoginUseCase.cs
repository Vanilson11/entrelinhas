using BetweenTheLines.Communication.Requests;
using BetweenTheLines.Communication.Responses;
using BetweenTheLines.Domain.Repositories;
using BetweenTheLines.Domain.Security.Criptography;
using BetweenTheLines.Domain.Security.Tokens;
using BetweenTheLines.Exception.ExceptionBase;

namespace BetweenTheLines.Application.UseCases.DoLogin;
public class DoLoginUseCase : IDoLoginUseCase
{
    private readonly IReadOnlyUsersRepository _readOnlyRepository;
    private readonly IPasswordEncripter _passwordEncripter;
    private readonly IAccessTokenGenerator _accessTokenGenerator;

    public DoLoginUseCase(IReadOnlyUsersRepository readOnlyRepository, IPasswordEncripter passwordEncripter, IAccessTokenGenerator accessTokenGenerator)
    {
        _passwordEncripter = passwordEncripter;
        _readOnlyRepository = readOnlyRepository;
        _accessTokenGenerator = accessTokenGenerator;
    }
    public async Task<ResponseRegisterUserJson> Execute(RequestDoLoginJson request)
    {
        var user = await _readOnlyRepository.GetByEmail(request.Email);

        if(user is null)
        {
            throw new InvalidLoginException();
        }

        var passwordMatch = _passwordEncripter.Verify(request.Password, user.Password);

        if(passwordMatch is false)
        {
            throw new InvalidLoginException();
        }

        return new ResponseRegisterUserJson()
        {
            Name = user.Name,
            Token = _accessTokenGenerator.Generate(user)
        };
    }
}
