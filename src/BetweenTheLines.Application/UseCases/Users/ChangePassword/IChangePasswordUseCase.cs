using BetweenTheLines.Communication.Requests;

namespace BetweenTheLines.Application.UseCases.Users.ChangePassword;

public interface IChangePasswordUseCase
{
    Task Execute(RequestChangePasswordJson request);
}
