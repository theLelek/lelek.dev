using lelek.dev.Models;
using lelek.dev.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace lelek.dev.Pages;

public class IndexModel(PostService postService) : PageModel {
    private const int LatestPostCount = 3;

    public IReadOnlyList<PostSummary> LatestPosts { get; private set; } = [];

    public void OnGet() {
        LatestPosts = postService.All.Take(LatestPostCount).ToList();
    }
}
