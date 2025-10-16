using ClientDb.Entity;

public static class InputSignUpHelper
{
    public static (User user, string password) ConsoleInput()
    {
        Console.Write("Enter username : ");
        var username = Console.ReadLine() ?? "";
        Console.Write("Enter password : ");
        var password = Console.ReadLine() ?? "";
        

        var user = new User
        {
            Username = username,
        };

        return (user, password);
    }
}