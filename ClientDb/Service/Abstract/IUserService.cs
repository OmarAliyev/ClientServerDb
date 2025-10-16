using ClientDb.Entity;

namespace ClientDb.Service.Abstract;

public interface IUserService
{
    User? SignIn(string username, string password);
    void SignUp(User user, string plainPassword);
}
