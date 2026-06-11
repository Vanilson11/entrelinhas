using BetweenTheLines.Domain.Security.Criptography;
using Moq;

namespace CommonTestUtilities;
public class PasswordEncripterBuilder
{
    private readonly Mock<IPasswordEncripter> _encrypter;

    public PasswordEncripterBuilder()
    {
        _encrypter = new Mock<IPasswordEncripter>();

        _encrypter.Setup(passwordEncripter => passwordEncripter.Encrypt(It.IsAny<string>())).Returns("string_criptography");
    }

    public PasswordEncripterBuilder Verify(string? password)
    {
        if(string.IsNullOrWhiteSpace(password) == false)
        {
            _encrypter.Setup(passwordEncripter => passwordEncripter.Verify(password, It.IsAny<string>())).Returns(true);
        }

        return this;
    }
    public IPasswordEncripter Build()
    {
        return _encrypter.Object;
    }
}
