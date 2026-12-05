namespace Bison.Core.Models;
public abstract class Post
{
    public int Id { get; set; }
    public string Text { get; set; }

    public DateTime Timestamp { get; set; }

    public Author Author { get; set; }

    public string? ImageUrl {get; set; }

    public string? ImageLicense { get; set; }
    public bool Edited { get; set; } = false;
}
