namespace BlogApi.Domain;

public class BlogPost
{
    public int? Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public bool CommentsEnabled { get; set; } = true;
}