using System.Net.Http;
using System.Text.Json;
using System.Text;
using System.Web;
namespace PortfolioWebsite.Services
{
    public class GitHubService
    {
        private readonly HttpClient _http;
        private readonly IConfiguration _config;
        private readonly string _username;

        public GitHubService(HttpClient http, IConfiguration config)
        {
            _http = http;
            _config = config;
            _username = _config["GitHub:Username"] ?? "";
            _http.DefaultRequestHeaders.UserAgent.ParseAdd("PortfolioBlogMvc-App");
        }

        // Get user README (via raw.githubusercontent or API)
        public async Task<string?> GetReadmeHtmlAsync()
        {
            if (string.IsNullOrEmpty(_username)) return null;
            // Try via raw README.md in main branch
            var url = $"https://raw.githubusercontent.com/{_username}/{_username}/main/README.md";
            try
            {
                var md = await _http.GetStringAsync(url);
                // Convert markdown to HTML (we'll convert in controller)
                return md;
            }
            catch
            {
                // fallback try README.md in repository list? or return null
                return null;
            }
        }

        // Get repos list (public)
        public async Task<List<GitHubRepo>> GetReposAsync()
        {
            var list = new List<GitHubRepo>();
            if (string.IsNullOrEmpty(_username)) return list;

            var url = $"https://api.github.com/users/{_username}/repos?per_page=100&sort=updated";
            var resp = await _http.GetAsync(url);
            if (!resp.IsSuccessStatusCode) return list;
            var stream = await resp.Content.ReadAsStreamAsync();
            using var doc = await JsonDocument.ParseAsync(stream);
            foreach (var e in doc.RootElement.EnumerateArray())
            {
                var repo = new GitHubRepo
                {
                    Name = e.GetProperty("name").GetString() ?? "",
                    HtmlUrl = e.GetProperty("html_url").GetString() ?? "",
                    Description = e.TryGetProperty("description", out var d) ? d.GetString() : null,
                    Homepage = e.TryGetProperty("homepage", out var h) ? h.GetString() : null
                };
                list.Add(repo);
            }
            return list;
        }

        // Optionally get markdown file from a repo path
        public async Task<string?> GetFileRawAsync(string repo, string path, string branch = "main")
        {
            if (string.IsNullOrEmpty(_username) || string.IsNullOrEmpty(repo) || string.IsNullOrEmpty(path)) return null;
            var url = $"https://raw.githubusercontent.com/{_username}/{repo}/{branch}/{HttpUtility.UrlPathEncode(path)}";
            try
            {
                return await _http.GetStringAsync(url);
            }
            catch
            {
                return null;
            }
        }
    }

    public class GitHubRepo
    {
        public string Name { get; set; } = "";
        public string? Description { get; set; }
        public string HtmlUrl { get; set; } = "";
        public string? Homepage { get; set; }
    }
}
