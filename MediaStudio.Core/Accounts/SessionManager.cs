namespace MediaStudio.Core.Accounts;

/// <summary>
/// Singleton: the one place the whole app asks "who is logged in?".
/// </summary>
public sealed class SessionManager
{
    // Lazy<T> creates the instance on first use and is thread-safe.
    private static readonly Lazy<SessionManager> _instance = new(() => new SessionManager());

    public static SessionManager Instance => _instance.Value;

    private SessionManager() { }

    public User? CurrentUser { get; private set; }

    public bool IsLoggedIn => CurrentUser is not null;

    public void Login(User user) => CurrentUser = user ?? throw new ArgumentNullException(nameof(user));

    public void Logout() => CurrentUser = null;
}
