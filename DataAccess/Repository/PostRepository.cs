using DataAccess.Data;
using DataAccess.Interfaces;
using DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class PostRepository : IPostRepository
    {
        private readonly MyDbContext _context;

        public PostRepository(MyDbContext context)
        {
            _context = context;
        }
        public async Task AddPostAsync(Post post)
        {
            await _context.Posts.AddAsync(post);
            await _context.SaveChangesAsync();
        }

        public async Task DeletePostAsync(Post Post)
        {
            _context.Posts.Remove(Post);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Post>> GetAllPostsAsync()
        {
            return await _context.Posts.ToListAsync();
        }

        public async Task<Post?> GetPostByIdAsync(int id)
        {
            var post = await _context.Posts.FindAsync(id);
            return post;
        }

        public async Task<IEnumerable<Post>?> GetPublishedPostsAsync()
        {
            return await _context.Posts.Where(p => p.IsPublished == true).ToListAsync();
        }

        public async Task<IEnumerable<Post>?> GetUnpublishedPostsAsync()
        {
            return await _context.Posts.Where(p => p.IsPublished == false).ToListAsync();
        }

        public async Task UpdatePostAsync(Post post)
        {
            var postToUpdate = await _context.Posts.FindAsync(post.Id);

            postToUpdate.Title = post.Title;
            postToUpdate.Author = post.Author;
            postToUpdate.Content = post.Content;
            postToUpdate.IsPublished = post.IsPublished;


            await _context.SaveChangesAsync();
        }
    }
}
