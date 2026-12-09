using Ganss.Xss;

namespace DiscussionBoard.Services;

public class HtmlSanitizationService
{
    private readonly HtmlSanitizer _sanitizer = new();

    public string Sanitize(string html)
    {
        return _sanitizer.Sanitize(html);
    }
}
