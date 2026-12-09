namespace DiscussionBoard.Services
{
    public interface IStatisticsService
    {
        public Task<int> CountTotalUsers();
        public Task<int> CountTotalForums();
        public Task<int> CountTotalThreads();
        public Task<int> CountTotalPosts();
    }
}
