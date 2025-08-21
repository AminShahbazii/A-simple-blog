using BusinessLogic.Interfaces;
using DataAccess.Models;
using Microsoft.AspNetCore.Mvc;

namespace SimpleBlog.Controllers
{
    public class PostController : Controller
    {

        private readonly IPostService _postService;

        public PostController (IPostService postService)
        {
            _postService = postService;
        }

        public async  Task<IActionResult> Index()
        {
            var posts = await _postService.GetAllPostsAsync();
            return View(posts);
        }

        public async Task<IActionResult> Show(int id)
        {
            var post = await _postService.GetPostByIdAsync(id);
            return View(post);
        }

        public async Task<IActionResult> GetPost(int id)
        {
            var post = await _postService.GetPostByIdAsync(id);

            return Json(new
            {
                id = post.Id,
                title = post.Title,
                content = post.Content,
                author = post.Author,
                createdAt = post.CreatedAt.ToString("yyyy/MM/dd")
            });
        }

        public async Task<IActionResult> Details(int id)
        {
            var post = await _postService.GetPostByIdAsync(id);

            if (post.IsPublished == false)
                ViewData["isPublished"] = "Unpublished";
            else
                ViewData["isPublished"] = "Published";


            return View(post);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create([Bind("Title ,Content ,Author,IsPublished")] Post post)
        {
            if (ModelState.IsValid)
            {
                await _postService.AddPostAsync(post);
                return RedirectToAction("Index");
            }

            return View(post);
        }


        public async Task<IActionResult> Edit(int id)
        {
            var post = await _postService.GetPostByIdAsync(id);

            if (post == null)
            {
                return NotFound();
            }

            return View(post);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, [Bind("Title,Content,Author,IsPublished")] Post post)
        {
            if (ModelState.IsValid)
            {
                post.Id = id;
                await _postService.UpdatePostAsync(post);
                return RedirectToAction("Index");
            }
            return View(post);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var post = await _postService.GetPostByIdAsync(id);

            if (post == null)
            {
                return NotFound();
            }
            return View(post);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _postService.DeletePostAsync(id);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> PublishedPosts()
        {
            var posts = await _postService.GetPublishedPostsAsync();
            return View(posts);
        }

        public async Task<IActionResult> UnpublishedPosts()
        {
            var posts = await _postService.GetUnpublishedPostsAsync();
            return View(posts);
        }
    }
}
