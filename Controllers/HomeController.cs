using Markdig;
using Microsoft.AspNetCore.Mvc;
using PortfolioWebsite.Services;
using PortfolioWebsite.Models;

public class HomeController : Controller
{
    private readonly GitHubService _gitHub;
    private readonly IConfiguration _config;

    public HomeController(GitHubService gitHub, IConfiguration config)
    {
        _gitHub = gitHub;
        _config = config;
    }

    public async Task<IActionResult> Index()
    {
        var readmeMd = await _gitHub.GetReadmeHtmlAsync();
        var readmeHtml = string.Empty;
        if (!string.IsNullOrEmpty(readmeMd))
        {
            // Convert markdown to HTML (Markdig)
            readmeHtml = Markdown.ToHtml(readmeMd);
        }

        var repos = await _gitHub.GetReposAsync();
        // Prepare top 6 repos as projects
        var projects = repos.Take(6).Select(r => new PortfolioWebsite.Models.Project
        {
            Name = r.Name,
            Description = r.Description,
            HtmlUrl = r.HtmlUrl,
            ImageUrl = r.Homepage // optional (if repo has homepage)
        }).ToList();

        ViewBag.ReadmeHtml = readmeHtml;
        return View(projects);
    }
}
