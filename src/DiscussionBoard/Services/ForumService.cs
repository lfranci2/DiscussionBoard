using DiscussionBoard.Data;
using DiscussionBoard.Models;
using Microsoft.EntityFrameworkCore;
using SQLitePCL;

namespace DiscussionBoard.Services
{
    public class ForumService
    {
        private readonly ApplicationDbContext _db;
        public ForumService(ApplicationDbContext context)
        {
            _db = context;
        }
        public async Task<List<Forum>> GetAllAsync()
        {
            return await _db.Forums
                .Where(f => !f.IsDeleted)
                .ToListAsync();
        }

        public async Task<Forum> AddAsync(Forum forum)
        {
            try
            {
                var entry = await _db.Forums.AddAsync(forum);
                await _db.SaveChangesAsync();
                return entry.Entity;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
