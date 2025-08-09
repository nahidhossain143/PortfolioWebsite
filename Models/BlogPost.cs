public class BlogPost
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Title { get; set; } = "";
    public string Slug => Title?.ToLower().Replace(' ', '-').Replace(".", "") ?? Id;
    public string Markdown { get; set; } = "";
    public DateTime Created { get; set; } = DateTime.UtcNow;
}
