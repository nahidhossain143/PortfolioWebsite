using Markdig;
using Microsoft.AspNetCore.Mvc;
using PortfolioWebsite.Models;
using PortfolioWebsite.Services;
using System.Text.Json;

public class BlogController : Controller
{
    private readonly GitHubService _gitHub;
    private readonly IHttpContextAccessor _accessor;

    private const string SessionBlogPostsKey = "BLOG_POSTS";
    private const string SessionCommentsKeyPrefix = "COMMENTS_"; // + postId

    public BlogController(GitHubService gitHub, IHttpContextAccessor accessor)
    {
        _gitHub = gitHub;
        _accessor = accessor;
    }

    // helper to read/write posts in session (no DB)
    private List<BlogPost> GetPostsFromSession()
    {
        var s = _accessor.HttpContext.Session.GetString(SessionBlogPostsKey);
        if (string.IsNullOrEmpty(s))
        {
            // fallback: create demo posts
            var demo = new List<BlogPost>
            {
                new BlogPost{ Title = "Welcome to my blog", Markdown = "# Hello\nThis is demo." },
                new BlogPost{ Title = "Second Post", Markdown = "This is another demo post."}
            };
            _accessor.HttpContext.Session.SetString(SessionBlogPostsKey, JsonSerializer.Serialize(demo));
            return demo;
        }
        return JsonSerializer.Deserialize<List<BlogPost>>(s) ?? new List<BlogPost>();
    }

    public IActionResult Index()
    {
        var posts = GetPostsFromSession();
        return View(posts.OrderByDescending(p => p.Created));
    }

    // Details: show one post and its comments
    public IActionResult Details(string id)
    {
        var posts = GetPostsFromSession();
        var post = posts.FirstOrDefault(p => p.Id == id || p.Slug == id);
        if (post == null) return NotFound();

        var comments = GetCommentsForPost(post.Id);
        ViewBag.PostHtml = Markdig.Markdown.ToHtml(post.Markdown ?? "");
        ViewBag.Comments = comments;
        return View(post);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AddComment(string postId, Comment comment)
    {
        if (!ModelState.IsValid)
        {
            TempData["CommentError"] = "Please fill the comment form correctly.";
            return RedirectToAction("Details", new { id = postId });
        }

        var comments = GetCommentsForPost(postId);
        comments.Add(comment);
        SaveCommentsForPost(postId, comments);

        TempData["CommentSuccess"] = "Comment added (stored in session).";
        return RedirectToAction("Details", new { id = postId });
    }

    // Helpers: session storage of comments
    private List<Comment> GetCommentsForPost(string postId)
    {
        var key = SessionCommentsKeyPrefix + postId;
        var s = _accessor.HttpContext.Session.GetString(key);
        if (string.IsNullOrEmpty(s)) return new List<Comment>();
        return JsonSerializer.Deserialize<List<Comment>>(s) ?? new List<Comment>();
    }

    private void SaveCommentsForPost(string postId, List<Comment> comments)
    {
        var key = SessionCommentsKeyPrefix + postId;
        _accessor.HttpContext.Session.SetString(key, JsonSerializer.Serialize(comments));
    }
}
