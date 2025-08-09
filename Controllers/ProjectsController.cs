using Microsoft.AspNetCore.Mvc;
using PortfolioWebsite.Services;
using PortfolioWebsite.Models;

public class ProjectsController : Controller
{
    private readonly GitHubService _gitHub;

    public ProjectsController(GitHubService gitHub)
    {
        _gitHub = gitHub;
    }

    public async Task<IActionResult> Index()
    {
        var repos = await _gitHub.GetReposAsync();
        var projects = repos.Select(r => new Project
        {
            Name = r.Name,
            Description = r.Description,
            HtmlUrl = r.HtmlUrl,
            ImageUrl = r.Homepage
        }).ToList();

        return View(projects);
    }
}
