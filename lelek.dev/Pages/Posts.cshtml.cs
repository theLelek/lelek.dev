using lelek.dev.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace lelek.dev.Pages;

public class PostsModel : PageModel {
    public IReadOnlyList<PostSummary> Posts { get; private set; } = [];

    public void OnGet() {
        Posts = PostIndex.All;
    }
}
