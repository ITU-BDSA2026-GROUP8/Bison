using Bison.Core.Models;
namespace Bison.Core.DTOs;

public class CommentDTO
{
    public bool Edited { get; set; }
    public string Text { get; set; } = string.Empty;
    public int Id { get; set; }
    public string Author {get;set;} =string.Empty;
    public string TimeStamp {get;set;}=string.Empty;
}