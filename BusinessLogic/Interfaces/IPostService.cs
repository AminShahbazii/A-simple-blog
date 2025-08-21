

using DataAccess.Models;

namespace BusinessLogic.Interfaces
{
    public interface IPostService
    {
        Task<IEnumerable<Post>> GetAllPostsAsync();
        Task<Post> GetPostByIdAsync(int id);
        Task AddPostAsync(Post post);
        Task UpdatePostAsync(Post post);
        Task DeletePostAsync(int id);
        Task<IEnumerable<Post>> GetPublishedPostsAsync();
        Task<IEnumerable<Post>> GetUnpublishedPostsAsync();

        Task PublishPostAsync(int id);
        Task UnpublishPostAsync(int id);

    }
}
