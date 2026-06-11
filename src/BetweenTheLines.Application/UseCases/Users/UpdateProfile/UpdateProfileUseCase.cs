using BetweenTheLines.Communication.Requests;
using BetweenTheLines.Domain.Repositories;
using BetweenTheLines.Domain.Services.LoggedUser;
using BetweenTheLines.Exception;
using BetweenTheLines.Exception.ExceptionBase;
using FluentValidation.Results;

namespace BetweenTheLines.Application.UseCases.Users.UpdateProfile;

public class UpdateProfileUseCase : IUpdateProfileUseCase
{
    private readonly ILoggedUser _loggedUser;
    private readonly IUpdateOnlyUsersRepository _updateOnlyUsersRepository;
    private readonly IReadOnlyUsersRepository _readOnlyUsersRepository;
    private readonly IUnitOffWork _unitOffWork;

    public UpdateProfileUseCase(
        ILoggedUser loggedUser,
        IUpdateOnlyUsersRepository updateOnlyUsersRepository,
        IReadOnlyUsersRepository readOnlyUsersRepository,
        IUnitOffWork unitOffWork
        )
    {
        _loggedUser = loggedUser;
        _updateOnlyUsersRepository = updateOnlyUsersRepository;
        _readOnlyUsersRepository = readOnlyUsersRepository;
        _unitOffWork = unitOffWork;
    }
    public async Task Execute(RequestUpdateProfileJson request)
    {
        var loggedUser = await _loggedUser.Get();

        await Validate(request, loggedUser.Email);

        var user = await _updateOnlyUsersRepository.GetById(loggedUser.Id);

        user.Name = request.Name;
        user.Email = request.Email;

        await _unitOffWork.Commit();
    }

    private async Task Validate(RequestUpdateProfileJson request, string currentEmail)
    {
        var result = new UpdateProfileValidator().Validate(request);

        if (currentEmail.Equals(request.Email) == false)
        {
            var userWithEmailAlreadyExists = await _readOnlyUsersRepository.EmailExists(request.Email);

            if (userWithEmailAlreadyExists)
            {
                result.Errors.Add(new ValidationFailure(string.Empty, ResourceErrorMessages.EMAIL_ALREADY_REGISTERED));
            }
        }

        if(result.IsValid is false)
        {
            var errorMessages = result.Errors.Select(e => e.ErrorMessage).ToList();

            throw new ErrorOnValidationException(errorMessages);
        }
    }
}
