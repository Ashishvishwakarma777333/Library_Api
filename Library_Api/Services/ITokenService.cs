using Library_Api.Models;

namespace Library_Api.Services
{
    public interface ITokenService
    {
        string CreateToken(Member member);
    }
}
