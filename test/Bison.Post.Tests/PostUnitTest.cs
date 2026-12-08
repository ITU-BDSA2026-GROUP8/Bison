namespace Bison.Post.Tests;
using Bison.Core.DTOs;
using Bison.Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

using Bison.Razor;
using Bison.Core.Models;

public class PostUnitTest
{

    [Fact]
    public void StoreObservation_WithSqlInjection_IsStoredAsPlainText()
    {
        using var connection = new SqliteConnection("Filename=:memory:");
        connection.Open();
        var options = new DbContextOptionsBuilder<BisonDBContext>().UseSqlite(connection).Options;
        using var context = new BisonDBContext(options);
        context.Database.EnsureCreated();
        var repo = new PostRepository(context);

        var malicious = "'; DROP TABLE Observations; --";
        repo.StoreObservation("hacker", malicious, "Aarhus", null, null);

        var posts = repo.GetObservations(1);
        Assert.Single(posts);
        Assert.Equal(malicious, posts[0].Text);
    }

    [Fact]
    public async Task PostDTOGetsMadeCorrectly()
    {
        var DTOhelper = new DTOHelper();
        var testDate = new DateTime(2004,9,26);
        var testAuthor = new Author();
        testAuthor.Id = "1";
        testAuthor.UserName = "Jens";
        testAuthor.Email = "jmbe@itu.dk";
        testAuthor.Posts = new List<Post>();
        var testDTO = new PostDTO();
        testDTO.Id = 2;
        testDTO.Text = "This is a test";
        testDTO.Author = testAuthor;
        testDTO.Timestamp = testDate;
        testDTO.ImageUrl = null;
        testDTO.Edited = false;

        var DTOMadeWithMethod = DTOhelper.createPostDTO("This is a test", testAuthor,new DateTime(2004,9,26),2,null,null, false);

        Assert.Equal(testDTO.Id, DTOMadeWithMethod.Id);
        Assert.Equal(testDTO.Author,DTOMadeWithMethod.Author);    
        Assert.Equal(testDTO.Text,DTOMadeWithMethod.Text);
        Assert.Equal(testDTO.Timestamp,DTOMadeWithMethod.Timestamp);
        Assert.Equal(testDTO.Edited,DTOMadeWithMethod.Edited);
    }
    [Fact]
    public async Task CommentDTOGetsMadeCorrectly()
    {
        var DTOhelper = new DTOHelper();
        var testDTO = new CommentDTO();
        testDTO.Text = "This is a comment for a test";
        testDTO.Id = 1;
        testDTO.Author="Test author";
        testDTO.TimeStamp="27/11/2026";
        testDTO.Edited=false;

        var DTOMadeWithMethod = DTOhelper.createCommentDTO("This is a comment for a test",1,"Test author","27/11/2026", false);

        Assert.Equal(testDTO.Text, DTOMadeWithMethod.Text);
        Assert.Equal(testDTO.Id,DTOMadeWithMethod.Id);
        Assert.Equal(testDTO.Author,DTOMadeWithMethod.Author);
        Assert.Equal(testDTO.TimeStamp,DTOMadeWithMethod.TimeStamp);
        Assert.Equal(testDTO.Edited,DTOMadeWithMethod.Edited);

    }
    [Fact]
    public async Task ProposalDTOGetMadeCorrectly()
    {
        var DTOhelper = new DTOHelper();
        var testDTO = new ProposalDTO();
        testDTO.Id = 12;
        testDTO.TimeStamp = "06/07/2026";
        testDTO.Author = "charles";
        testDTO.DanishVernacularName = "Det her er et dansk navn";

        var DTOMadeWithMethod = DTOhelper.createProposalDTO("charles", 12,"Det her er et dansk navn", "06/07/2026");

        Assert.Equal(testDTO.Id, DTOMadeWithMethod.Id);
        Assert.Equal(testDTO.TimeStamp, DTOMadeWithMethod.TimeStamp);
        Assert.Equal(testDTO.Author, DTOMadeWithMethod.Author);
        Assert.Equal(testDTO.DanishVernacularName, DTOMadeWithMethod.DanishVernacularName);
    }
}
