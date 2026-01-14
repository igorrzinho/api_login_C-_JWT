namespace ApiAutenticacaoDotNet8.Entities
{
    public class User
    {


        public User(string name, string email, string password, int id = 0 )
        {
            Id = id;
            Name = name;
            Email = email;
            Password = password;
        }

        public int Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string Password { get; private set; } = string.Empty;
    }
}
