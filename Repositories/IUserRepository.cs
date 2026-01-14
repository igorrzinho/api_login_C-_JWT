using ApiAutenticacaoDotNet8.Entities;

namespace ApiAutenticacaoDotNet8.Repositories
{
    public interface IUserRepository
    {
        Task<User> GetUser(string email, string password);
        Task<User> CreateUser(User user);
    }
}
