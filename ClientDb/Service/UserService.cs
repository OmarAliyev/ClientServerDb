using ClientDb.DbContext;
using ClientDb.Entity;

public class UserService
{
    private readonly ClientDbContext _db;

    public UserService(ClientDbContext db)
    {
        _db = db;
    }

    public User? SignIn(string username, string password)
    {
        return _db.Users.FirstOrDefault(u => u.Username == username && u.Password == password);
    }

    public bool SignUp(User user, string password)
    {
        if (_db.Users.Any(u => u.Username == user.Username))
        {
            Console.WriteLine("This user already using.");
            return false;
        }

        user.Password = password;
        _db.Users.Add(user);
        _db.SaveChanges();
        Console.WriteLine("Sign Up succesfully!");
        return true;
    }
}
