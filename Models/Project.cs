namespace PortfolioWebsite.Models
{
    public class Project
    {
        public string Name { get; set; } = "";
        public string? Description { get; set; }
        public string HtmlUrl { get; set; } = "";
        public string? ImageUrl { get; set; } // you can use repo homepage or default image
    }
}
