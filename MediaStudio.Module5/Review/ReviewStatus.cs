namespace MediaStudio.Module5.Review;

/// <summary>Where a project is in the review workflow.</summary>
public enum ReviewStatus
{
    Draft,
    InReview,
    Approved,
    Rejected,
    Published
}

public static class ReviewStatusText
{
    /// <summary>"In review" instead of "InReview".</summary>
    public static string ToText(this ReviewStatus status)
        => status == ReviewStatus.InReview ? "In review" : status.ToString();
}
