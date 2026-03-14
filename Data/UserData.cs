using showbudz.Models;

namespace showbudz.Data;

public static class UserData
{
    // In-memory user store (acts like a simple database)
    public static List<User> Users { get; } = new List<User>
    {
        new User { Id = 1, Name = "Demo User", Email = "demo@showbudz.com", Password = "demo123" }
    };

    private static int _nextId = 2;

    public static User? FindByEmail(string email)
        => Users.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

    public static User? Login(string email, string password)
        => Users.FirstOrDefault(u =>
            u.Email.Equals(email, StringComparison.OrdinalIgnoreCase) &&
            u.Password == password);

    public static User Register(string name, string email, string password)
    {
        var user = new User { Id = _nextId++, Name = name, Email = email, Password = password };
        Users.Add(user);
        return user;
    }
}
