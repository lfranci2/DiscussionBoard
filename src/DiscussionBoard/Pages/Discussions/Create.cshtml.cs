using System.Security.Claims;
using DiscussionBoard.Data;
using DiscussionBoard.Models;
using DiscussionBoard.Services;
using Ganss.Xss;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace DiscussionBoard.Pages.Discussions
{
    [Authorize]
    public class Create : PageModel
    {
        [BindProperty]
        public CreateModel Input { get; set; } = new();
        private readonly ApplicationDbContext _db;
        private readonly ILogger<Create> _logger;
        private readonly DiscussionThreadService  _threadService;
        private readonly HtmlSanitizationService  _sanitizer;

        public Create(ApplicationDbContext db,  ILogger<Create> logger,  DiscussionThreadService threadService,  HtmlSanitizationService sanitizer)
        {
            _db = db;
            _logger = logger;
            _threadService = threadService;
            _sanitizer = sanitizer;
        }

        public void OnGet(int forumId)
        {

        }

        public async Task<IActionResult> OnPostAsync(int forumId)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("ModelState is invalid with title {Title} and content {Content}",
                    Input.Title,
                    Input.Content);
                return Page();
            }
            var sanitizedContent = _sanitizer.Sanitize(Input.Content);
            string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                _logger.LogWarning("Failed to create thread: user ID is null");
                return Challenge();
            }

            var forumExists = await _db.Forums.AnyAsync(f => f.Id == forumId);

            if (!forumExists)
            {
                _logger.LogWarning("Forum {ForumId} does not exist", forumId);
                return NotFound();
            }

            var thread = new DiscussionThread
            {
                Title = Input.Title,
                Content = sanitizedContent,
                ApplicationUserId = userId,
                ForumId = forumId
            };
            await _threadService.AddAsync(thread);
            await _db.SaveChangesAsync();
            _logger.LogInformation("Discussion Thread {ThreadId} created in forum {ForumId}", thread.Id, thread.ForumId);
            return RedirectToPage("/Discussions/Details", new { threadId = thread.Id });
        }
    }
}
