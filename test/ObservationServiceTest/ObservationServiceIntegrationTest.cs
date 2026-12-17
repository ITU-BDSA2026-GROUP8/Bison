using Bison.Infrastructure.Services;
using Bison.Infrastructure.Repositories;
using Xunit.Sdk;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Bison.Core.Models;

namespace ObservationServiceTest;


public class ObservationFixture
{
    private ServiceProvider testapp;
    public ObservationFixture()
    {
        var builder = new ServiceCollection();
        builder.AddScoped<IObservationService, ObservationService>();
        builder.AddScoped<IPostRepository, PostRepository>();
        var sqliteDbPath = Path.Combine(AppContext.BaseDirectory, "ObsServiceTest.db");
        var connectionString = $"Data Source={sqliteDbPath}";   
        builder.AddDbContext<BisonDBContext>(options => options.UseSqlite(connectionString));

        testapp = builder.BuildServiceProvider();

        using (var scope = testapp.CreateScope())
        {
            var dbcontext = scope.ServiceProvider.GetRequiredService<BisonDBContext>();
            dbcontext.Database.Migrate();
            TaxonInitializer.SeedTaxons(dbcontext);
        }
    }

    public IServiceScope CreateScope()
    {
        var scope = testapp.CreateScope();
        return scope;   
    }

    public void ResetDatabase()
    {
        using (var scope = testapp.CreateScope())
        {
            var dbcontext = scope.ServiceProvider.GetRequiredService<BisonDBContext>();
            dbcontext.Observations.ExecuteDelete();
            dbcontext.Authors.ExecuteDelete();
            dbcontext.Proposals.ExecuteDelete();
            dbcontext.Comments.ExecuteDelete();
            dbcontext.Database.ExecuteSqlRaw("DELETE FROM sqlite_sequence;");
        }
    }
}
public class ObservationServiceIntegrationTest :IClassFixture<ObservationFixture>, IDisposable 
{
    private IServiceScope testScope;

    public ObservationServiceIntegrationTest(ObservationFixture fixture)
    {
        fixture.ResetDatabase();
        testScope = fixture.CreateScope();
    }



    [Fact]
    public void PostHasId1IfItisTheFirstPoststored()
    {
        var observationService = testScope.ServiceProvider.GetRequiredService<IObservationService>();
        var author = "Jens";
        var message = "This is a test message";
        var location = "ITU";
        var ImageUrl = "";
        var license = "";
        var testId = 1;
        observationService.StoreObservation(author,message,location, ImageUrl, license);

        var Observations = observationService.GetObservations(1);
        var observation = Observations.First();

        Assert.Equal(testId,observation.Id);
    }

    [Fact]
    public void GetObservationOnAnEmptyDataBaseReturnsAnEmptyList()
    {
        var observationService = testScope.ServiceProvider.GetRequiredService<IObservationService>();
        var Observations = observationService.GetObservations(1);
        Assert.Empty(Observations);
    }

    [Fact]
    public void PutObservationIntoDatabaseWorks()
    {
        var observationService = testScope.ServiceProvider.GetRequiredService<IObservationService>();
        var Observations = observationService.GetObservations(1);
        Assert.Empty(Observations);
        var author = "Jens";
        var message = "This is a test message";
        var location = "ITU";
        var ImageUrl = "";
        var license = "";
        observationService.StoreObservation(author,message,location, ImageUrl, license);

        Observations = observationService.GetObservations(1);
        Assert.NotEmpty(Observations);
        var observation = Observations.First();
        Assert.Equal(author, observation.Author.ToString());
        Assert.Equal(message, observation.Text.ToString());
    }

    [Fact]
    public void RunnningPostDeleteOnAListWithOnePostResultsInAnEmptyList()
    {
        var observationService = testScope.ServiceProvider.GetRequiredService<IObservationService>();
        var Observations = observationService.GetObservations(1);
        Assert.Empty(Observations);
        
        var author = "Jens";
        var message = "This is a test message";
        var location = "ITU";
        var ImageUrl = "";
        var license = "";
        observationService.StoreObservation(author,message,location, ImageUrl, license);
        Observations = observationService.GetObservations(1);
        var observation = Observations.First(); 
        Assert.NotEmpty(Observations);

        observationService.PostDelete(author,true,observation.Id);
        Observations = observationService.GetObservations(1);
        Assert.Empty(Observations);
    }

    [Fact]
    public void EditPostChangesTheTextOfThePost()
    {
        var observationService = testScope.ServiceProvider.GetRequiredService<IObservationService>();
        var author = "Jens";
        var message = "This is a test message";
        var location = "ITU";
        var ImageUrl = "";
        var license = "";
        var editMessage = "This is an edited message";
        var observationId = 1;
        observationService.StoreObservation(author,message,location, ImageUrl, license);

        var observation = observationService.GetObservation(observationId);

        Assert.NotEqual(editMessage, observation.Text);

        observationService.EditPost(author, editMessage, observationId);

        observation = observationService.GetObservation(observationId);

        Assert.Equal(editMessage, observation.Text);
    }
    
    [Fact]
    public void StoringACommentUnderAPostResultsInItBeingLinkedToTheObservation()
    {
        var observationService = testScope.ServiceProvider.GetRequiredService<IObservationService>();
        var author = "Jens";
        var message = "This is a test message";
        var location = "ITU";
        var ImageUrl = "";
        var license = "";
        var observationId = 1;
        observationService.StoreObservation(author,message,location, ImageUrl, license);   

        var commentAuthor = "Johan";
        var commentMessage = "This is a site for birds";
        observationService.StoreComment(commentAuthor,commentMessage,observationId);

        var commentList = observationService.GetCommentsForObservation(observationId);
        var comment = commentList.First();

        Assert.NotEmpty(commentList);
        Assert.Equal(commentAuthor, comment.Author);
        Assert.Equal(commentMessage,comment.Text);
    }

    [Fact]
    public void EditingACommentReturnsADifferentMessage()
    {
        
        var observationService = testScope.ServiceProvider.GetRequiredService<IObservationService>();
        var author = "Jens";
        var message = "This is a test message";
        var location = "ITU";
        var ImageUrl = "";
        var license = "";
        var observationId = 1;
        observationService.StoreObservation(author,message,location, ImageUrl, license);   

        var commentAuthor = "Johan";
        var commentMessage = "This is a site for birds";
        var editMessage = "Sorry that was rude";
        observationService.StoreComment(commentAuthor,commentMessage,observationId);

        var commentList = observationService.GetCommentsForObservation(observationId);
        var comment = commentList.First();
        var commentId = comment.Id;

        Assert.False(comment.Edited);
        observationService.EditComment(commentAuthor, editMessage, commentId);

        commentList = observationService.GetCommentsForObservation(observationId);
        comment = commentList.First();

        Assert.True(comment.Edited);
        Assert.NotEqual(comment.Text, commentMessage);
        Assert.Equal(comment.Text, editMessage);
    }

    [Fact]
    public void DeletingACommentFromAPostWith1CommentReturnsAnEmptyCommentList()
    {   
        var observationService = testScope.ServiceProvider.GetRequiredService<IObservationService>();
        var author = "Jens";
        var message = "This is a test message";
        var location = "ITU";
        var ImageUrl = "";
        var license = "";
        var observationId = 1;
        observationService.StoreObservation(author,message,location, ImageUrl, license);   

        var commentAuthor = "Johan";
        var commentMessage = "This is a site for birds";
        observationService.StoreComment(commentAuthor,commentMessage,observationId);
        var commentList = observationService.GetCommentsForObservation(observationId);
        var comment = commentList.First();
        var commentId = comment.Id;

        Assert.NotEmpty(commentList);
        
        observationService.DeleteComment(commentAuthor, true, commentId);
        
        commentList = observationService.GetCommentsForObservation(observationId);

        Assert.Empty(commentList);
    }

    [Fact]
    public void AddingAProposalToAPostReturnsANonEmptyProposalList()
    {
        var observationService = testScope.ServiceProvider.GetRequiredService<IObservationService>();
        var author = "Jens";
        var message = "This is a test message";
        var location = "ITU";
        var ImageUrl = "";
        var license = "";
        var observationId = 1;
        observationService.StoreObservation(author,message,location, ImageUrl, license);  

        var proposalAuthor = "Johannes";
        var danishName = "Fiskehejre";
        observationService.StoreProposal(proposalAuthor,observationId,danishName);

        var proposalList = observationService.GetProposalsForObservation(observationId);
        Assert.NotEmpty(proposalList);

        var proposal = proposalList.First();
        Assert.Equal(danishName, proposal.DanishVernacularName);
    }

    [Fact]
    public void editingAProposalReturnsADifferentVernacularName()
    {
        var observationService = testScope.ServiceProvider.GetRequiredService<IObservationService>();
        var author = "Jens";
        var message = "This is a test message";
        var location = "ITU";
        var ImageUrl = "";
        var license = "";
        var observationId = 1;
        observationService.StoreObservation(author,message,location, ImageUrl, license);  

        var proposalAuthor = "Johannes";
        var danishName = "Fiskehejre";
        var proposalEdit = "Suler";
        observationService.StoreProposal(proposalAuthor,observationId,danishName);

        var proposalList = observationService.GetProposalsForObservation(observationId);
        var proposal = proposalList.First();

        Assert.NotEqual(proposalEdit,proposal.DanishVernacularName);

        observationService.EditProposal(proposalAuthor,proposalEdit,proposal.Id);

        
        proposalList = observationService.GetProposalsForObservation(observationId);
        proposal = proposalList.First();

        Assert.Equal(proposalEdit, proposal.DanishVernacularName);
    }

    [Fact]
    public void GetObservationsFromAuthorOnlyReturnsObservationsTheyHaveMade()
    {
        var observationService = testScope.ServiceProvider.GetRequiredService<IObservationService>();
        var author = "Jens";
        var message = "This is a test message";
        var location = "ITU";
        var ImageUrl = "";
        var license = "";
        observationService.StoreObservation(author,message,location, ImageUrl, license);  

        
        var otherAuthor = "Jacob";
        var otherMessage = "This is a another test message";
        var otherLocation = "ITU";
        var otherImageUrl = "";
        var otherLicense = "";
        observationService.StoreObservation(otherAuthor,otherMessage,otherLocation, otherImageUrl, otherLicense); 

        var authorObservations = observationService.GetObservationsFromAuthor("Jens",1);
        var Observations = observationService.GetObservations(1);


        Assert.NotEmpty(authorObservations);

        Assert.Single(authorObservations); 

        Assert.True(Observations.Count() > authorObservations.Count());

        var observation = authorObservations.First();

        Assert.Equal(author, observation.Author.ToString());
        Assert.Equal(message, observation.Text);
        Assert.NotEqual(otherAuthor, observation.Author.ToString());
    }

    [Fact]
    public void GetCommentsFromAuthorOnlyReturnsCommentsTheyHaveMade()
    {
        var observationService = testScope.ServiceProvider.GetRequiredService<IObservationService>();
        var author = "Jens";
        var message = "This is a test message";
        var location = "ITU";
        var ImageUrl = "";
        var license = "";
        var observationId = 1;
        observationService.StoreObservation(author,message,location, ImageUrl, license); 

        var commentAuthor = "Johan";
        var commentMessage = "This is a site for birds";
        observationService.StoreComment(commentAuthor,commentMessage,observationId);
        var otherCommentAuthor = "Jacob";
        var otherCommentMessage = "That was rude Joahn";
        observationService.StoreComment(otherCommentAuthor,otherCommentMessage,observationId);

        var authorComments = observationService.GetCommentsFromAuthor("Johan");
        var commentList = observationService.GetCommentsForObservation(observationId);

        Assert.NotEmpty(authorComments);
        Assert.True(commentList.Count() > authorComments.Count() );

        var authorComment = authorComments.First();

        Assert.Equal(commentAuthor, authorComment.Author);
        Assert.Equal(commentMessage, authorComment.Text);

        Assert.NotEqual(otherCommentAuthor, authorComment.Author);
        Assert.NotEqual(otherCommentMessage, authorComment.Text);
    }

    [Fact]
    public void DeletingObservationFromAuthorDeletesAllObservationsTheyHaveMade()
    {
        var observationService = testScope.ServiceProvider.GetRequiredService<IObservationService>();
        var author = "Jens";
        var message = "This is a test message";
        var location = "ITU";
        var ImageUrl = "";
        var license = "";
        observationService.StoreObservation(author,message,location, ImageUrl, license); 
        
        message = "This is a another test message";
        location = "KU";
        ImageUrl = "";
        license = "";
        observationService.StoreObservation(author,message,location, ImageUrl, license); 

        var Observations = observationService.GetObservationsFromAuthor(author,1);

        Assert.NotEmpty(Observations);
        Assert.True(1 < Observations.Count());

        observationService.DeleteObservationsFromAuthor(author);

        Observations = observationService.GetObservationsFromAuthor(author,1);
        
        Assert.NotEqual(1 , Observations.Count());
        Assert.Empty(Observations);
    }

    [Fact]
    public void DeletingCommentsFromAnAuthorDeletesAllCommentsTheyHave()
    {
        var observationService = testScope.ServiceProvider.GetRequiredService<IObservationService>();
        var author = "Jens";
        var message = "This is a test message";
        var location = "ITU";
        var ImageUrl = "";
        var license = "";
        var observationId = 1;
        observationService.StoreObservation(author,message,location, ImageUrl, license); 
        
        var commentAuthor = "Johan";
        var commentMessage = "This is a site for birds";
        observationService.StoreComment(commentAuthor,commentMessage,observationId);
        
        commentMessage = "Also you should add a picture";
        observationService.StoreComment(commentAuthor,commentMessage,observationId);

        var authorComments = observationService.GetCommentsFromAuthor(commentAuthor);

        Assert.NotEmpty(authorComments);
        Assert.True(1 < authorComments.Count());

        observationService.DeleteCommentsFromAuthor(commentAuthor);

        authorComments = observationService.GetCommentsFromAuthor(commentAuthor);

        Assert.NotEqual(1,authorComments.Count());
        Assert.Empty(authorComments);
    }

    [Fact]
    public void AnonimisizeAuthorResultInAuthorNameBeingChangedToAonymous()
    {
        var observationService = testScope.ServiceProvider.GetRequiredService<IObservationService>();
        var author = "Jens";
        var message = "This is a test message";
        var location = "ITU";
        var ImageUrl = "";
        var license = "";
        var observationId = 1;
        observationService.StoreObservation(author,message,location, ImageUrl, license); 
        
        
        var commentAuthor = "Jens";
        var commentMessage = "This is a good post";
        observationService.StoreComment(commentAuthor,commentMessage,observationId);

        var observationList = observationService.GetObservationsFromAuthor(author,1);
        var observation = observationList.First();

        var commentList = observationService.GetCommentsForObservation(observationId);
        var comment = commentList.First();

        Assert.Equal(author, observation.Author.ToString());
        Assert.Equal(commentAuthor, comment.Author);

        observationService.AnonimisizeAuthor(author);

        observation = observationService.GetObservation(observationId);
        
        commentList = observationService.GetCommentsForObservation(observationId);
        comment = commentList.First();

        Assert.NotEmpty(commentList);

        Assert.Equal("anonymous", observation.Author.ToString());
        Assert.Equal("anonymous", comment.Author);
    }
    
    [Fact]
    public void DeleteAuthorResultsInThatYouCantFindPostsOrCommentsMadeByThatAuthor()
    {
        var observationService = testScope.ServiceProvider.GetRequiredService<IObservationService>();
        var author = "Jens";
        var message = "This is a test message";
        var location = "ITU";
        var ImageUrl = "";
        var license = "";
        var observationId = 1;
        observationService.StoreObservation(author,message,location, ImageUrl, license); 
        
        
        var commentAuthor = "Jens";
        var commentMessage = "This is a good post";
        observationService.StoreComment(commentAuthor,commentMessage,observationId);

        var observationList = observationService.GetCommentsFromAuthor(author);
        var commentList = observationService.GetCommentsFromAuthor(author);

        Assert.NotEmpty(observationList);
        Assert.NotEmpty(commentList);

        observationService.DeleteAuthor(author);

        observationList = observationService.GetCommentsFromAuthor(author);
        commentList = observationService.GetCommentsFromAuthor(author);

        Assert.Empty(observationList);
        Assert.Empty(commentList);
    }
    
        
    
    public void Dispose()
    {
    }
}
