namespace BlogApi.Domain;

public class BlogPost
{
    public int Id { get; set; } = default;
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
}