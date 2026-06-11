using BetweenTheLines.Communication.Requests;

namespace BetweenTheLines.Application.UseCases.Users.UpdateProfile;

public interface IUpdateProfileUseCase
{
    Task Execute(RequestUpdateProfileJson request);
}
