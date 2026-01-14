using ApiAutenticacaoDotNet8.DTO;
namespace ApiAutenticacaoDotNet8.Services
{
    public interface IUserService
    {
        Task<dynamic> GenerateToken(string email, string password);
        Task<User> CreateUser(UserDto user);
    }
}
