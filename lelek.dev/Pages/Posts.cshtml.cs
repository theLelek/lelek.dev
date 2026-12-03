using lelek.dev.Models;
using lelek.dev.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace lelek.dev.Pages;

public class PostsModel(PostService postService) : PageModel {
    public IReadOnlyList<PostSummary> Posts { get; private set; } = [];

    public void OnGet() {
        Posts = postService.All;
    }
}
