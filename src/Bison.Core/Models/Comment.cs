namespace Bison.Core.Models;
public class Comment : Post
{
    public bool Edited { get; set; } = false;
    public Observation Observation { get; set; }
}