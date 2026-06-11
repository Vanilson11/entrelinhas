using BetweenTheLines.Communication.Requests;
using BetweenTheLines.Communication.Responses;

namespace BetweenTheLines.Application.UseCases.DoLogin;
public interface IDoLoginUseCase
{
    Task<ResponseRegisterUserJson> Execute(RequestDoLoginJson request);
}
