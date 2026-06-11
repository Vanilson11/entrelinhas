using BetweenTheLines.Communication.Responses;

namespace BetweenTheLines.Application.UseCases.Users.GetProfile;

public interface IGetProfileUserUseCase
{
    Task<ResponseUserProfileJson> Execute();
}
