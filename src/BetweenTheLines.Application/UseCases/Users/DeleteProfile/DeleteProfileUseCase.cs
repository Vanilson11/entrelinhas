using BetweenTheLines.Domain.Repositories;
using BetweenTheLines.Domain.Services.LoggedUser;
using BetweenTheLines.Exception;
using BetweenTheLines.Exception.ExceptionBase;

namespace BetweenTheLines.Application.UseCases.Users.DeleteProfile;

public class DeleteProfileUseCase : IDeleteProfileUseCase
{
    private readonly ILoggedUser _loggedUser;
    private readonly IWriteOnlyUsersRepository _writeOnlyUsersRepository;
    private readonly IUpdateOnlyUsersRepository _updateOnlyUsersRepository;
    private readonly IUnitOffWork _unitOffWork;

    public DeleteProfileUseCase(
        ILoggedUser loggedUser,
        IWriteOnlyUsersRepository writeOnlyUsersRepository,
        IUpdateOnlyUsersRepository updateOnlyUsersRepository,
        IUnitOffWork unitOffWork
        )
    {
        _loggedUser = loggedUser;
        _writeOnlyUsersRepository = writeOnlyUsersRepository;
        _updateOnlyUsersRepository = updateOnlyUsersRepository;
        _unitOffWork = unitOffWork;
    }

    public async Task Execute()
    {
        var loggedUser = await _loggedUser.Get();

        var userToDelete = await _updateOnlyUsersRepository.GetById(loggedUser.Id);

        _writeOnlyUsersRepository.Delete(userToDelete);

        await _unitOffWork.Commit();
    }
}
