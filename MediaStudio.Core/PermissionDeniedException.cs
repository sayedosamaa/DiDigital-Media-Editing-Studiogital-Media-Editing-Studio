namespace MediaStudio.Core;

/// <summary>
/// Thrown when the logged-in user's role does not allow an operation.
/// The GUI catches it and shows the message.
/// </summary>
public class PermissionDeniedException : Exception
{
    public PermissionDeniedException(string message) : base(message) { }
}
