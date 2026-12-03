using lelek.dev.Models;
using lelek.dev.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace lelek.dev.Pages;

public class PostModel(PostService postService) : PageModel {
    public Post Post { get; private set; } = null!;

    public IActionResult OnGet(string slug) {
        var post = postService.Get(slug);
        if (post is null) {
            return NotFound();
        }

        Post = post;
        return Page();
    }
}
