
using System.Security.Claims;
using DiscussionBoard.Models;
using DiscussionBoard.Pages.Discussions;
using DiscussionBoard.Services;
using DiscussionBoard.Tests.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;
using Create = DiscussionBoard.Pages.Forums.Create;
using DiscussionCreate = DiscussionBoard.Pages.Discussions.Create;
using PostCreate = DiscussionBoard.Pages.Discussions.Details;

namespace DiscussionBoard.Tests
{
    public sealed class HtmlSanitizationTests
    {
        [Fact(DisplayName = "Forum creation sanitizes malicious HTML")]
        public async Task CreateForumSanitizesDescription()
        {
            await using var fixture = await DatabaseFixture.CreateAsync();
            await using var db = fixture.CreateContext();

            var forumService = new ForumService(db);
            var logger = NullLogger<Create>.Instance;
            var sanitizer = new HtmlSanitizationService();
            var page = new Create(db, logger, forumService, sanitizer);

            page.PageContext = new Microsoft.AspNetCore.Mvc.RazorPages.PageContext
            {
                HttpContext = new DefaultHttpContext()
            };

            page.PageContext.HttpContext.User = new ClaimsPrincipal(
                new ClaimsIdentity(
                    new[]
                    {
                        new Claim(ClaimTypes.NameIdentifier, "test-user")
                    },
                    "Test"
                )
            );

            page.Input.Name = "Test Forum";
            page.Input.Description =
                "<p>Hello world</p>" +
                "<script>alert('XSS')</script>" +
                "<img src='x' onerror='alert(1)'>";

            var result = await page.OnPostAsync();

            var forum = db.Forums.FirstOrDefault(f => f.Name == "Test Forum");

            Assert.NotNull(forum);
            Assert.DoesNotContain("<script", forum.Description);
            Assert.DoesNotContain("onerror", forum.Description);
            Assert.Contains("<p>", forum.Description);
        }

        [Fact(DisplayName = "Thread creation sanitizes malicious HTML")]
        public async Task CreateThreadSanitizesDescription()
        {
            await using var fixture = await DatabaseFixture.CreateAsync();
            await using var db = fixture.CreateContext();

            var threadService = new DiscussionThreadService(db);
            var logger = NullLogger<DiscussionCreate>.Instance;
            var sanitizer = new HtmlSanitizationService();
            var page = new DiscussionCreate(db, logger, threadService, sanitizer);

            page.PageContext = new Microsoft.AspNetCore.Mvc.RazorPages.PageContext
            {
                HttpContext = new DefaultHttpContext()
            };

            var user = new ApplicationUser();
            db.Users.Add(user);
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);

            page.PageContext.HttpContext.User = new ClaimsPrincipal(
                new ClaimsIdentity(
                    new[]
                    {
                        new Claim(ClaimTypes.NameIdentifier, user.Id)
                    },
                    "Test"
                )
            );

            var forum = new Forum
            {
                Name = "Test Forum",
                Description = "A forum for testing"
            };

            db.Forums.Add(forum);
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);

            page.Input.Title = "Test Thread";
            page.Input.Content =
                "<p>Hello world</p>" +
                "<script>alert('XSS')</script>" +
                "<img src='x' onerror='alert(1)'>";

            var result = await page.OnPostAsync(forum.Id);

            var thread = db.DiscussionThreads.FirstOrDefault(f => f.Title == "Test Thread");

            Assert.NotNull(thread);
            Assert.DoesNotContain("<script", thread.Content);
            Assert.DoesNotContain("onerror", thread.Content);
            Assert.Contains("<p>", thread.Content);
        }

        [Fact(DisplayName = "Post creation sanitizes malicious HTML")]
        public async Task CreatePostSanitizesDescription()
        {
            await using var fixture = await DatabaseFixture.CreateAsync();
            await using var db = fixture.CreateContext();

            var postService = new PostService(db);
            var logger = NullLogger<PostCreate>.Instance;
            var sanitizer = new HtmlSanitizationService();
            var page = new PostCreate(db, postService, logger, sanitizer);

            page.PageContext = new Microsoft.AspNetCore.Mvc.RazorPages.PageContext
            {
                HttpContext = new DefaultHttpContext()
            };

            var user = new ApplicationUser();
            db.Users.Add(user);
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);

            page.PageContext.HttpContext.User = new ClaimsPrincipal(
                new ClaimsIdentity(
                    new[]
                    {
                        new Claim(ClaimTypes.NameIdentifier, user.Id)
                    },
                    "Test"
                )
            );

            var forum = new Forum
            {
                Name = "Test Forum",
                Description = "A forum for testing"
            };

            db.Forums.Add(forum);
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);

            var thread = new DiscussionThread
            {
                Title = "Test Thread",
                Content = "A thread for testing",
                ApplicationUserId = user.Id,
                ForumId = forum.Id
            };

            db.DiscussionThreads.Add(thread);
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);

            page.Input.Title = "Test Post";
            page.Input.Content =
                "<p>Hello world</p>" +
                "<script>alert('XSS')</script>" +
                "<img src='x' onerror='alert(1)'>";

            var result = await page.OnPostAsync(thread.Id);

            var post = db.Posts.FirstOrDefault(f => f.Title == "Test Post");

            Assert.NotNull(post);
            Assert.DoesNotContain("<script", post.Content);
            Assert.DoesNotContain("onerror", post.Content);
            Assert.Contains("<p>", post.Content);
        }
    }
}
