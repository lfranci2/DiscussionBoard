using DiscussionBoard.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DiscussionBoard.Pages;

public class IndexModel : PageModel
{
    private readonly IStatisticsService _statisticsService;

    public IndexModel(IStatisticsService statisticsService)
    {
        _statisticsService = statisticsService;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        ViewData["TotalUsers"] = await _statisticsService.CountTotalUsers();
        ViewData["TotalForums"] = await _statisticsService.CountTotalForums();
        ViewData["TotalThreads"] = await _statisticsService.CountTotalThreads();
        ViewData["TotalPosts"] = await _statisticsService.CountTotalPosts();
        return Page();
    }
}
