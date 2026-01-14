using ApiAutenticacaoDotNet8.Migrations;
using ApiAutenticacaoDotNet8.Repositories;
using ApiAutenticacaoDotNet8.DTO;
using Microsoft.AspNetCore.Mvc;

namespace ApiAutenticacaoDotNet8.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly TokenGenerator _tokenGenerator; 

        public UserService(IUserRepository userRepository, TokenGenerator tokenGenerator)
        {
            _userRepository = userRepository;
            _tokenGenerator = tokenGenerator;
        }

        public async Task<dynamic> GenerateToken(string email, string password)
        {
            var user = await _userRepository.GetUser(email, password);

            if (user == null)
            {
                return new
                {
                    message = "Usuário ou senha invalidos!"
                };
            }

            return _tokenGenerator.Generator(user);
        }

        public async Task<User> CreateUser(UserDto userDto)
        {
            var user = new User
            {
                Username = userDto.Username,
                Email = userDto.Email,
                Password = userDto.Password
            };
            
            return await _userRepository.CreateUser(user);
        }
    }
}