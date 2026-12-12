using MediaStudio.Core.Accounts;

namespace MediaStudio.Module1.Accounts;

/// <summary>
/// Register, log in and log out. Login state is kept in the SessionManager singleton.
/// </summary>
public class AccountService
{
    private readonly UserRepository _users;

    public AccountService(UserRepository users) => _users = users;

    public User Register(string name, string email)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required");
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new ArgumentException("A valid email is required");

        var user = new User { Name = name.Trim(), Email = email.Trim() };
        _users.Add(user);
        return user;
    }

    public User Login(string email)
    {
        var user = _users.FindByEmail(email)
                   ?? throw new InvalidOperationException($"No account found for {email}");

        SessionManager.Instance.Login(user);
        return user;
    }

    public void Logout() => SessionManager.Instance.Logout();

    public IReadOnlyList<User> GetAllUsers() => _users.GetAll();
}
