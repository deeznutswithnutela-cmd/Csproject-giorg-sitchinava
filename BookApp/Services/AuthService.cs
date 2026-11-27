using System.Security.Cryptography;
using System.Text;
using BookApp.Interfaces;
using BookApp.Models;

namespace BookApp.Services;

public class AuthService : IAuthService
{
    private readonly IFileService<User> fileService;

    public AuthService(IFileService<User> fileService)
    {
        this.fileService = fileService;
    }

    public bool UsernameExists(string username)
    {
        return fileService.Load()
            .Any(user => user.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
    }

    public User Register(string username, string password)
    {
        List<User> users = fileService.Load();

        User newUser = new User
        {
            Username = username,
            PasswordHash = HashPassword(password)
        };

        users.Add(newUser);
        fileService.Save(users);

        return newUser;
    }

    public User? Login(string username, string password)
    {
        string passwordHash = HashPassword(password);

        return fileService.Load()
            .FirstOrDefault(user =>
                user.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                user.PasswordHash == passwordHash);
    }

    private string HashPassword(string password)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(password);
        byte[] hash = SHA256.HashData(bytes);

        return Convert.ToHexString(hash);
    }
}
