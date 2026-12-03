namespace lelek.dev.Models;

/// <summary>Metadata shown in post listings (home page + /posts).</summary>
public record PostSummary(
    string Title,
    string Slug,
    DateOnly Date,
    string Description,
    IReadOnlyList<string> Tags);

/// <summary>A full post: its metadata plus the rendered HTML body.</summary>
public record Post(PostSummary Summary, string Html);
