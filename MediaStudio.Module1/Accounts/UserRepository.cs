using MediaStudio.Core.Accounts;

namespace MediaStudio.Module1.Accounts;

/// <summary>
/// In-memory store of registered users.
/// </summary>
public class UserRepository
{
    private readonly List<User> _users = new();

    public void Add(User user)
    {
        ArgumentNullException.ThrowIfNull(user);
        if (FindByEmail(user.Email) is not null)
            throw new InvalidOperationException($"An account with email {user.Email} already exists");

        _users.Add(user);
    }

    public User? FindByEmail(string email)
        => _users.FirstOrDefault(u => string.Equals(u.Email, email?.Trim(), StringComparison.OrdinalIgnoreCase));

    public IReadOnlyList<User> GetAll() => _users.AsReadOnly();
}
