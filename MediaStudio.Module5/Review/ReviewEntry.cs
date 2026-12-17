using MediaStudio.Core.Accounts;

namespace MediaStudio.Module5.Review;

/// <summary>One step in a project's review history: who moved it, from where to where, and their comment.</summary>
public sealed record ReviewEntry(DateTime When, User By, ReviewStatus From, ReviewStatus To, string Comment)
{
    public string Change => $"{From.ToText()} → {To.ToText()}";
}
