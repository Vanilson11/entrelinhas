using AutoMapper;
using BetweenTheLines.Communication.Requests;
using BetweenTheLines.Communication.Responses;
using BetweenTheLines.Domain.Entities;
using BetweenTheLines.Domain.Repositories;
using BetweenTheLines.Domain.Security.Criptography;
using BetweenTheLines.Domain.Security.Tokens;
using BetweenTheLines.Exception;
using BetweenTheLines.Exception.ExceptionBase;
using FluentValidation.Results;

namespace BetweenTheLines.Application.UseCases.Users.Register;
public class RegisterUserUseCase : IRegisterUserUseCase
{
    private readonly IMapper _mapper;
    private readonly IPasswordEncripter _passwordEncripter;
    private readonly IReadOnlyUsersRepository _readOnlyRepository;
    private readonly IWriteOnlyUsersRepository _writeOnlyRepository;
    private readonly IUnitOffWork _unitOffWork;
    private readonly IAccessTokenGenerator _accessTokenGenerator;

    public RegisterUserUseCase(
        IReadOnlyUsersRepository readOnlyRepository,
        IMapper mapper,
        IPasswordEncripter passwordEncripter,
        IWriteOnlyUsersRepository writeOnlyRepository,
        IUnitOffWork unitOffWork,
        IAccessTokenGenerator accessTokenGenerator)
    {
        _readOnlyRepository = readOnlyRepository;
        _mapper = mapper;
        _passwordEncripter = passwordEncripter;
        _writeOnlyRepository = writeOnlyRepository;
        _unitOffWork = unitOffWork;
        _accessTokenGenerator = accessTokenGenerator;
    }
    public async Task<ResponseRegisterUserJson> Execute(RequestUserJson request)
    {
        await Validate(request);

        var user = _mapper.Map<User>(request);
        user.Password = _passwordEncripter.Encrypt(request.Password);
        user.UserIdentifier = Guid.NewGuid();

        await _writeOnlyRepository.Add(user);

        await _unitOffWork.Commit();

        return new ResponseRegisterUserJson() { Name = user.Name, Token = _accessTokenGenerator.Generate(user) };
    }

    private async Task Validate(RequestUserJson request)
    {
        var result = new UserUseCaseValidator().Validate(request);
        var emailExists = await _readOnlyRepository.EmailExists(request.Email);

        if (emailExists)
        {
            result.Errors.Add(new ValidationFailure(string.Empty, ResourceErrorMessages.EMAIL_ALREADY_REGISTERED));
        }

        if(result.IsValid is false)
        {
            var errorMessages = result.Errors.Select(errorMessage => errorMessage.ErrorMessage).ToList();

            throw new ErrorOnValidationException(errorMessages);
        }
    }
}
