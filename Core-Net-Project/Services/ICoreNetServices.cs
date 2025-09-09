using Core_Net_Project.Model;

namespace Core_Net_Project.Services
{
    public interface ICoreNetServices
    {
        Task<Post?> CreatePostAsync(string title, string body);
        Task<bool> DeletePostAsync(Guid id);
        Task<Post?> GetPostByIdAsync(Guid id);
        Task<List<Post>> GetPostsAsync(int page = 1, int pageSize = 20, string? title = null, DateTime? from = null, DateTime? to = null);
        Task<Post?> UpdatePostAsync(Guid id, string title, string body);
        void InvalidateCache(Guid postId);

    }
}
