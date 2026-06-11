using BetweenTheLines.Communication.Requests;
using BetweenTheLines.Domain.Repositories;
using BetweenTheLines.Domain.Security.Criptography;
using BetweenTheLines.Domain.Services.LoggedUser;
using BetweenTheLines.Exception;
using BetweenTheLines.Exception.ExceptionBase;
using FluentValidation.Results;

namespace BetweenTheLines.Application.UseCases.Users.ChangePassword;

public class ChangePasswordUseCase : IChangePasswordUseCase
{
    private readonly ILoggedUser _loggedUser;
    private readonly IUpdateOnlyUsersRepository _updateOnlyUsersRepository;
    private readonly IPasswordEncripter _passwordEncripter;
    private readonly IUnitOffWork _unitOffWork;

    public ChangePasswordUseCase(
        ILoggedUser loggedUser,
        IUpdateOnlyUsersRepository updateOnlyUsersRepository,
        IPasswordEncripter passwordEncripter,
        IUnitOffWork unitOffWork
        )
    {
        _loggedUser = loggedUser;
        _updateOnlyUsersRepository = updateOnlyUsersRepository;
        _passwordEncripter = passwordEncripter;
        _unitOffWork = unitOffWork;
    }
    public async Task Execute(RequestChangePasswordJson request)
    {
        var loggedUser = await _loggedUser.Get();

        await Validate(request, loggedUser.Password);

        var user = await _updateOnlyUsersRepository.GetById(loggedUser.Id);

        user.Password = _passwordEncripter.Encrypt(request.NewPassword);

        _updateOnlyUsersRepository.Update(user);

        await _unitOffWork.Commit();
    }

    private async Task Validate(RequestChangePasswordJson request, string currentPasswordHash)
    {
        var result = new ChangePasswordValidator().Validate(request);

        var passwordMatch = _passwordEncripter.Verify(request.CurrentPassword, currentPasswordHash);

        if(passwordMatch is false)
        {
            result.Errors.Add(new ValidationFailure(string.Empty, ResourceErrorMessages.CURRENT_PASSWORD_DIFFERENT_PASSWORD));
        }

        if (result.IsValid is false)
        {
            var errors = result.Errors.Select(e => e.ErrorMessage).ToList();

            throw new ErrorOnValidationException(errors);
        }
    }
}
