using BetweenTheLines.Communication.Requests;
using BetweenTheLines.Communication.Responses;

namespace BetweenTheLines.Application.UseCases.Users.Register;
public interface IRegisterUserUseCase
{
    Task<ResponseRegisterUserJson> Execute(RequestUserJson request);
}
