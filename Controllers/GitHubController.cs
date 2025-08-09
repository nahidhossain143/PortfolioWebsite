using Microsoft.AspNetCore.Mvc;
using PortfolioWebsite.Services;
using Markdig; // For markdown to HTML conversion

namespace PortfolioWebsite.Controllers
{
    public class GitHubController : Controller
    {
        private readonly GitHubService _gitHubService;

        public GitHubController(GitHubService gitHubService)
        {
            _gitHubService = gitHubService;
        }

        public async Task<IActionResult> Index()
        {
            var readmeMd = await _gitHubService.GetReadmeHtmlAsync();
            var repos = await _gitHubService.GetReposAsync();

            // Convert markdown to HTML using Markdig
            string readmeHtml = "";
            if (!string.IsNullOrEmpty(readmeMd))
            {
                readmeHtml = Markdown.ToHtml(readmeMd);
            }

            ViewBag.ReadmeHtml = readmeHtml;
            ViewBag.Repos = repos;

            return View();
        }
    }
}
