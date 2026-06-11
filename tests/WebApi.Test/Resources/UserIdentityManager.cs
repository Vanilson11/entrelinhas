using BetweenTheLines.Domain.Entities;

namespace WebApi.Test.Resources;

public class UserIdentityManager
{
    private readonly string _password;
    private readonly string _token;
    private readonly User _user;
    public UserIdentityManager(string password, string token, User user)
    {
        _password = password;
        _token = token;
        _user = user;
    }

    public string GetPassword() => _password;
    public string GetToken() => _token;
    public string GetName() => _user.Name;
    public string GetEmail() => _user.Email;
    public long GetUserId() => _user.Id;
    public User GetUser() => _user;
}
