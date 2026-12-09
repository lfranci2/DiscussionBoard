using DiscussionBoard.Models;
using DiscussionBoard.Tests.Infrastructure;

namespace DiscussionBoard.Tests
{
    public sealed class StatisticsServiceTests
    {
        [Fact(DisplayName = "StatisticsService counts total users")]
        public async Task CountTotalUsersReturnsCorrectCount()
        {
            await using var fixture = await DatabaseFixture.CreateAsync();
            await using var db = fixture.CreateContext();

            db.Users.AddRange(
                new ApplicationUser(),
                new ApplicationUser(),
                new ApplicationUser()
            );

            await db.SaveChangesAsync(TestContext.Current.CancellationToken);

            object? result = await ServiceTestHarness.CallAsync(
                ServiceTestHarness.Service("StatisticsService", db),
                "CountTotalUsers");

            Assert.Equal(3, Convert.ToInt32(result));
        }

        [Fact(DisplayName = "StatisticsService counts total forums")]
        public async Task CountTotalForumsReturnsCorrectCount()
        {
            await using var fixture = await DatabaseFixture.CreateAsync();
            await using var db = fixture.CreateContext();

            db.Forums.AddRange(
                new Forum(),
                new Forum()
            );

            await db.SaveChangesAsync(TestContext.Current.CancellationToken);

            object? result = await ServiceTestHarness.CallAsync(
                ServiceTestHarness.Service("StatisticsService", db),
                "CountTotalForums");

            Assert.Equal(2, Convert.ToInt32(result));
        }

        [Fact(DisplayName = "StatisticsService counts total threads")]
        public async Task CountTotalThreadsReturnsCorrectCount()
        {
            await using var fixture = await DatabaseFixture.CreateAsync();
            await using var db = fixture.CreateContext();

            var user = new ApplicationUser();
            db.Users.Add(user);
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);

            var forum = new Forum
            {
                Name = "Test Forum",
                Description = "A forum for testing"
            };
            db.Forums.Add(forum);
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
            db.DiscussionThreads.AddRange(
                new DiscussionThread {  ForumId = forum.Id, ApplicationUserId = user.Id },
                new DiscussionThread {  ForumId = forum.Id, ApplicationUserId = user.Id },
                new DiscussionThread {  ForumId = forum.Id, ApplicationUserId = user.Id }
            );

            await db.SaveChangesAsync(TestContext.Current.CancellationToken);

            object? result = await ServiceTestHarness.CallAsync(
                ServiceTestHarness.Service("StatisticsService", db),
                "CountTotalThreads");

            Assert.Equal(3, Convert.ToInt32(result));
        }

        [Fact(DisplayName = "StatisticsService counts total posts")]
        public async Task CountTotalPostsReturnsCorrectCount()
        {
            await using var fixture = await DatabaseFixture.CreateAsync();
            await using var db = fixture.CreateContext();

            // Arrange

            // Create user
            var user = new ApplicationUser();
            db.Users.Add(user);
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);

            // Create forum
            var forum = new Forum
            {
                Name = "Test Forum",
                Description = "A forum for testing"
            };

            db.Forums.Add(forum);
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);

            // Create discussion thread
            var thread = new DiscussionThread
            {
                Title = "Test Thread",
                Content = "Testing content",
                ForumId = forum.Id,
                ApplicationUserId = user.Id
            };

            db.DiscussionThreads.Add(thread);
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);

            // Create posts
            db.Posts.AddRange(
                new Post
                {
                    Title = "Post 1",
                    Content = "First test post",
                    DiscussionThreadId = thread.Id,
                    ApplicationUserId = user.Id
                },
                new Post
                {
                    Title = "Post 2",
                    Content = "Second test post",
                    DiscussionThreadId = thread.Id,
                    ApplicationUserId = user.Id
                }
            );

            await db.SaveChangesAsync(TestContext.Current.CancellationToken);

            // Act
            object? result = await ServiceTestHarness.CallAsync(
                ServiceTestHarness.Service("StatisticsService", db),
                "CountTotalPosts");

            // Assert
            Assert.Equal(2, Convert.ToInt32(result));
        }
    }
}
