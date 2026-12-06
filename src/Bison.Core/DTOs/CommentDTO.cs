using Bison.Core.Models;
namespace Bison.Core.DTOs;

public class CommentDTO
{
    public string Text { get; set; } = string.Empty;
    public int Id { get; set; }
    public string Author {get;set;} =string.Empty;
    public string TimeStamp {get;set;}=string.Empty;
    public bool Edited {get;set;}
}