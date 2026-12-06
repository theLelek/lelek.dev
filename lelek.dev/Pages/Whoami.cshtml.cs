using lelek.dev.Models;
using lelek.dev.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace lelek.dev.Pages;

public class WhoamiModel(PostService postService) : PageModel {
    public Post WhoamiPost { get; private set; } = null!;

    public IActionResult OnGet() {
        if (postService.Whoami is null) {
            return NotFound();
        }

        WhoamiPost = postService.Whoami;
        return Page();
    }
}
