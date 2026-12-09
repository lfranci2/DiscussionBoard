using DiscussionBoard.Data;
using Microsoft.EntityFrameworkCore;

namespace DiscussionBoard.Services
{
    public class StatisticsService : IStatisticsService
    {
        private readonly ApplicationDbContext _db;

        public StatisticsService(ApplicationDbContext context)
        {
            _db = context;
        }

        public async Task<int> CountTotalUsers()
        {
            return await _db.Users.CountAsync();
        }

        public async Task<int> CountTotalForums()
        {
            return await _db.Forums.CountAsync(f => f.IsDeleted == false);
        }

        public async Task<int> CountTotalThreads()
        {
            return await _db.DiscussionThreads.CountAsync(f => f.IsDeleted == false);
        }

        public async Task<int> CountTotalPosts()
        {
            return await _db.Posts.CountAsync(f => f.IsDeleted == false);
        }
    }
}
