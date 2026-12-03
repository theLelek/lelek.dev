namespace lelek.dev.Models;

/// <summary>Metadata shown in post listings (home page + /posts).</summary>
public record PostSummary(
    string Title,
    string Slug,
    DateOnly Date,
    string Description,
    IReadOnlyList<string> Tags);

/// <summary>
/// Temporary in-memory post index until posts are loaded from files/a database.
/// Add entries here to make them show up on the site.
/// </summary>
public static class PostIndex {
    public static IReadOnlyList<PostSummary> All { get; } = new List<PostSummary> {
        // new("My first post", "my-first-post", new DateOnly(2026, 12, 3),
        //     "A short teaser shown on the card.", ["dotnet", "web"]),
    }.OrderByDescending(p => p.Date).ToList();
}
