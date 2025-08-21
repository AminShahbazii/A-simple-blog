

using BusinessLogic.Interfaces;
using DataAccess.Interfaces;
using DataAccess.Models;

namespace BusinessLogic.Services
{
    public class PostServices : IPostService
    {
        private readonly IPostRepository _postRepository;
        public PostServices(IPostRepository postRepository)
        {
            _postRepository = postRepository;
        }

        public async Task AddPostAsync(Post post)
        {
            if (post == null)
            {
                throw new ArgumentNullException(nameof(post), "Post cannot be null.");
            }

            if (string.IsNullOrWhiteSpace(post.Title) || string.IsNullOrWhiteSpace(post.Content))
            {
                throw new ArgumentException("Post title/content cannot be empty.", nameof(post.Title));
            }

            await _postRepository.AddPostAsync(post);
        }

        public async Task DeletePostAsync(int id)
        {
            var post = await GetPostByIdAsync(id);

            await _postRepository.DeletePostAsync(post);
        }

        public async Task<IEnumerable<Post>> GetAllPostsAsync()
        {
            return await _postRepository.GetAllPostsAsync() ?? new List<Post>();
        }

        public async Task<Post> GetPostByIdAsync(int id)
        {
            var post = await _postRepository.GetPostByIdAsync(id);

            if (post == null)
            {
                throw new KeyNotFoundException($"Post with ID {id} not found.");
            }

            return post;
        }

        public async Task<IEnumerable<Post>> GetPublishedPostsAsync()
        {
            var posts = await _postRepository.GetPublishedPostsAsync();

            if (posts == null)
            {
                throw new KeyNotFoundException("No published posts found.");
            }
            return posts;
        }

        public async Task<IEnumerable<Post>> GetUnpublishedPostsAsync()
        {
            var posts = await _postRepository.GetUnpublishedPostsAsync();

            if (posts == null)
            {
                throw new KeyNotFoundException("No unpublished posts found.");
            }
            return posts;
        }

        public async Task PublishPostAsync(int id)
        {
            var post = await GetPostByIdAsync(id);

            if (post == null)
            {
                throw new KeyNotFoundException($"Post with ID {id} not found.");
            }

            post.IsPublished = true;

            await _postRepository.UpdatePostAsync(post);

        }

        public async Task UnpublishPostAsync(int id)
        {
            var post = await GetPostByIdAsync(id);

            if (post == null)
            {
                throw new KeyNotFoundException($"Post with ID {id} not found.");
            }

            post.IsPublished = false;

            await _postRepository.UpdatePostAsync(post);
        }

        public async Task UpdatePostAsync(Post post)
        {
            if (post == null)
            {
                throw new ArgumentNullException(nameof(post), "Post cannot be null.");
            }

            if (string.IsNullOrWhiteSpace(post.Title) || string.IsNullOrWhiteSpace(post.Content))
            {
                throw new ArgumentException("Post title/content cannot be empty.", nameof(post.Title));
            }

            var existPost = await GetPostByIdAsync(post.Id);


            await _postRepository.UpdatePostAsync(post);
        }
    }
}
