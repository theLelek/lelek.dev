using lelek.dev.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace lelek.dev.Pages;

public class IndexModel : PageModel {
    private const int LatestPostCount = 3;

    public IReadOnlyList<PostSummary> LatestPosts { get; private set; } = [];

    public void OnGet() {
        LatestPosts = PostIndex.All.Take(LatestPostCount).ToList();
    }
}
