using BetweenTheLines.Domain.Entities;
using BetweenTheLines.Domain.Security.Tokens;
using BetweenTheLines.Domain.Services.LoggedUser;
using BetweenTheLines.Infrastructure.DataAccess;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace BetweenTheLines.Infrastructure.Services.LoggedUser;

internal class LoggedUser : ILoggedUser
{
    private readonly ITokenProvider _tokenProvider;
    private readonly BetweenTheLinesDbContext _dbContext;
    public LoggedUser(ITokenProvider tokenProvider, BetweenTheLinesDbContext dbContext)
    {
        _tokenProvider = tokenProvider;
        _dbContext = dbContext;
    }
    public async Task<User> Get()
    {
        var token = _tokenProvider.GetTokenOnRequest();
        var jwtSecurityTokenHandler = new JwtSecurityTokenHandler();
        var jwtSecurityToken = jwtSecurityTokenHandler.ReadJwtToken(token);
        var identifier = jwtSecurityToken.Claims.First(claim => claim.Type == ClaimTypes.Sid).Value;

        return await _dbContext.Users.AsNoTracking().FirstAsync(user => user.UserIdentifier == Guid.Parse(identifier));
    }
}
