using Bison.Core.Models;

namespace Bison.Core.DTOs;

public class PostDTO
{
    public string Location { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public string Author { get; set; } = null!;
    public string Timestamp { get; set; }
    public int Id { get; set; }
    public string? ImageUrl {get; set; }
    public string? ImageLicense { get; set; }
    public bool Edited {get;set;}
}

