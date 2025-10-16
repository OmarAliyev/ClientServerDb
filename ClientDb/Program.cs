using ClientDb.DbContext;
using ClientDb.Entity;
using System.Net;
using System.Net.Sockets;
using System.Text;

var db = new ClientDbContext();
var userService = new UserService(db);

User? currentUser = null;

while (true)
{
    Console.Write("1 - Sign Up , 2 - Sign In : ");
    if (!int.TryParse(Console.ReadLine(), out int choice))
    {
        Console.WriteLine("Wrong choice.");
        continue;
    }

    if (choice == 1)
    {
        Console.Write("Username: ");
        var username = Console.ReadLine() ?? "";
        Console.Write("Password: ");
        var password = Console.ReadLine() ?? "";

        var user = new User { Username = username };
        userService.SignUp(user, password);
    }
    else if (choice == 2)
    {
        Console.Write("Username: ");
        var username = Console.ReadLine() ?? "";
        Console.Write("Password: ");
        var password = Console.ReadLine() ?? "";

        var user = userService.SignIn(username, password);

        if (user == null)
        {
            Console.WriteLine("Wrong username or password!");
            continue;
        }

        Console.WriteLine($"Hello, {user.Username}!");
        currentUser = user;
        break;
    }
}

if (currentUser == null)
{
    Console.WriteLine("You must to sing in");
    return;
}

Console.Clear();
Console.WriteLine($"[{currentUser.Username}] connected to server!");

var client = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
client.Bind(new IPEndPoint(IPAddress.Any, 0));
var serverEP = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 45678);

new Thread(() =>
{
    var buffer = new byte[1024];
    EndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);
    while (true)
    {
        int len = client.ReceiveFrom(buffer, ref remoteEP);
        var msg = Encoding.UTF8.GetString(buffer, 0, len);
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"\n{msg}");
        Console.ResetColor();
    }
})
{ IsBackground = true }.Start();

while (true)
{
    Console.Write("> ");
    var text = Console.ReadLine() ?? "";

    if (string.IsNullOrWhiteSpace(text)) continue;

    var message = $"[{currentUser.Username}]: {text}";
    var data = Encoding.UTF8.GetBytes(message);
    client.SendTo(data, serverEP);
}
