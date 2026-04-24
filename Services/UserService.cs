// Services/UserService.cs
public class UserService
{
    private static List<User> _users = new()
    {
        new User { Id = 1, Name = "John" },
        new User { Id = 2, Name = "Jane" }
    };

    public List<User> GetAll() => _users;

    public User Add(User user)
    {
        user.Id = _users.Count + 1;
        _users.Add(user);
        return user;
    }
}