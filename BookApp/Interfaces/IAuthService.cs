using BookApp.Models;

namespace BookApp.Interfaces;

public interface IAuthService
{
    bool UsernameExists(string username);
    User Register(string username, string password);
    User? Login(string username, string password);
}
