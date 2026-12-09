using System.Security.Claims;
using DiscussionBoard.Authorization;
using DiscussionBoard.Data;
using DiscussionBoard.Models;
using DiscussionBoard.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Ganss.Xss;

namespace DiscussionBoard.Pages.Forums
{
    [Authorize(Roles = ApplicationRoles.Admin)]
    public class Create : PageModel
    {
        [BindProperty]
        public CreateForumModel Input { get; set; } = new();
        private readonly ApplicationDbContext _db;
        private readonly ILogger<Create> _logger;
        private readonly ForumService _forumService;
        private readonly HtmlSanitizationService  _sanitizer;

        public Create(ApplicationDbContext db, ILogger<Create> logger,  ForumService forumService,  HtmlSanitizationService sanitizer)
        {
            _db = db;
            _logger = logger;
            _forumService = forumService;
            _sanitizer = sanitizer;
        }

        public void OnGet()
        {

        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("ModelState is invalid with title {Name} and content {Description}",
                    Input.Name,
                    Input.Description);
                return Page();
            }
            var sanitizedDescription = _sanitizer.Sanitize(Input.Description);
            string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                _logger.LogWarning("Failed to create forum: user ID is null");
                return Challenge();
            }

            var forum = new Forum
            {
                Name = Input.Name,
                Description = sanitizedDescription
            };

            await _forumService.AddAsync(forum);
            await _db.SaveChangesAsync();
            _logger.LogInformation("Forum {ForumId} created", forum.Id);
            return RedirectToPage("/Forums/Details", new { id = forum.Id });
        }
    }
}
