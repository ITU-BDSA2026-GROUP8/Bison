namespace PlaywrightTests;

using System.Diagnostics;
using System.Security.AccessControl;
using System.Text.RegularExpressions;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;


[TestFixture]
public class Playwright : PageTest
{
    private Process _serverProcess;
    private string _testEmail = string.Empty;
    [SetUp]
    public async Task Setup()
    {
        _testEmail = $"test-{Guid.NewGuid():N}@example.com";
        var projectPath = Path.GetFullPath(Path.Combine
        (AppContext.BaseDirectory, "../../../../../src/Bison.Razor"));
        _serverProcess = Process.Start(new ProcessStartInfo
        {
            FileName = "dotnet",
            Arguments = $"run --project \"{projectPath}\" --no-build --urls http://localhost:5273",
            UseShellExecute = false,
        })!;

        using var http = new HttpClient();
        for (var i = 0; i < 60; i++)
        {
            try { await http.GetAsync("http://localhost:5273/");return;}
            catch {await Task.Delay(500);}
        }
        throw new Exception ("Server did not start in time!");
        
    }

    [Test]
    public async Task goingToLinkGetsYouToPublicTimeline()
    {
        await Page.GotoAsync("http://localhost:5273");
        await Expect(Page).ToHaveTitleAsync("Public timeline");
    }

    [Test]
    public async Task clickingRegisterGetsYouToRegisterPage()
    {
        await Page.GotoAsync("http://localhost:5273");
        var registerLocator = Page.GetByText("Register", new () {Exact = true});
        await Expect(registerLocator).ToHaveAttributeAsync("href", "/Identity/Account/Register");
        await registerLocator.ClickAsync();
        await Expect(Page).ToHaveURLAsync("http://localhost:5273/Identity/Account/Register");
    }

    [Test]
    public async Task clickingLoginGetYouToLoginPage()
    {
        await Page.GotoAsync("http://localhost:5273");
        var loginLocator = Page.GetByText("Login", new () {Exact = true});
        await Expect(loginLocator).ToHaveAttributeAsync("href", "/Identity/Account/Login");
        await loginLocator.ClickAsync();
        await Expect(Page).ToHaveURLAsync("http://localhost:5273/Identity/Account/Login");
    }

    [Test]
    public async Task NextAndPreviousButtonsNavigateCorrectly()
    {
        await Page.GotoAsync("http://localhost:5273");
        var buttonLocator = Page.GetByRole(AriaRole.Button , new () {Name = "next page"}).First;
        await buttonLocator.ClickAsync();
        await Expect(Page).ToHaveURLAsync("http://localhost:5273/?page=2");
        buttonLocator = Page.GetByRole(AriaRole.Button , new () {Name = "previous page"}).First;
        await buttonLocator.ClickAsync();
        await Expect(Page).ToHaveURLAsync("http://localhost:5273/?page=1");
    }
    
    [Test]
    public async Task YouCanRegisterLoginMakeAPostEditAndDeleteIt()
    {

        await Page.GotoAsync("http://localhost:5273");
        var registerLocator = Page.GetByText("Register", new () {Exact = true});
        await Expect(registerLocator).ToHaveAttributeAsync("href", "/Identity/Account/Register");
        await registerLocator.ClickAsync();
        // Register
        await Expect(Page).ToHaveURLAsync("http://localhost:5273/Identity/Account/Register");
        
        var LoginLocator = Page.GetByRole(AriaRole.Textbox , new () { Name = "Email" });
        await LoginLocator.FillAsync(_testEmail);

        LoginLocator = Page.GetByRole(AriaRole.Textbox , new () { Name = "Password", Exact = true });
        await LoginLocator.FillAsync("john12");

        LoginLocator = Page.GetByRole(AriaRole.Textbox , new () { Name = "Confirm Password"});
        await LoginLocator.FillAsync("john12");

        var buttonLocator = Page.GetByRole(AriaRole.Button, new () { Name = "Register" });
        await buttonLocator.ClickAsync();

        //Confirm account

        var ConfirmLink = Page.GetByText("Click here to confirm your account");
        await ConfirmLink.ClickAsync();

        var Loginlink = Page.GetByText("Login");
        await Loginlink.ClickAsync();

        
        //Login 
        await Expect(Page).ToHaveURLAsync("http://localhost:5273/Identity/Account/Login");

        var LoginLink = Page.GetByRole(AriaRole.Link, new () { Name = "Login" });
        await LoginLink.ClickAsync();

        var LoginBox = Page.GetByRole(AriaRole.Textbox, new () { Name = "Email" });
        await LoginBox.FillAsync(_testEmail);

        LoginBox = Page.GetByRole(AriaRole.Textbox, new () { Name = "Password" });
        await LoginBox.FillAsync("john12");

        LoginLink = Page.GetByRole(AriaRole.Button, new () { Name = "Log in "});
        await LoginLink.ClickAsync();

        //create post
        await Expect(Page).ToHaveURLAsync("http://localhost:5273");

        var PostBox = Page.GetByRole(AriaRole.Textbox, new () { Name = "Message" });
        await PostBox.FillAsync("I saw a Test!");

        PostBox = Page.GetByRole(AriaRole.Textbox, new () { Name = "Location" });
        await PostBox.FillAsync("ITU");

        var PostButton = Page.GetByRole(AriaRole.Button, new () { Name = "Post Observation" });
        await PostButton.ClickAsync();

        // Go to User profile
        var UserLink = Page.GetByRole(AriaRole.Link, new () { Name = "My Observations" });
        await UserLink.ClickAsync();

        await Expect(Page).ToHaveURLAsync($"http://localhost:5273/{_testEmail}");
        // Expect the post to exist
        var postText = Page.GetByText($"{_testEmail} I saw a Test!");
        //await Expect(postText).ToHaveTextAsync("test@test.com I saw a Test!");

        var PostLink = Page.GetByRole(AriaRole.Link, new () { Name = "View observation details" });
        await PostLink.ClickAsync();

        var Editform = Page.Locator("#EditPost");

        await Editform.FillAsync("Nevermind it was a bird");

        var EditButton = Page.GetByRole(AriaRole.Button, new () { Name = "Edit post" });
        Page.Dialog += async (_, dialog) => {
            await dialog.AcceptAsync();
        };
        await EditButton.ClickAsync();

        // Expect to see text indicating the post is edited;
        var editedText = Page.GetByText("Edited");
        await Expect(editedText).ToHaveTextAsync("Edited");

        var DeleteButton = Page.GetByRole(AriaRole.Button, new () { Name = "Delete Post" });
        await DeleteButton.ClickAsync();

        await UserLink.ClickAsync();

        var observationtext = Page.GetByText("There are no Observations so far.");
        await Expect(observationtext).ToHaveTextAsync("There are no Observations so far.");     

        // Delete the user so the test passes on repeat
        var aboutmeLink = Page.GetByText("About Me"); 
        await Expect(aboutmeLink).ToHaveAttributeAsync("href",$"/About_Me/{_testEmail}"); 
        await aboutmeLink.ClickAsync();

        var deleteUser = Page.GetByText("Delete User");
        await deleteUser.ClickAsync();

        //Expect that the user is deleted

        var deletedUser = Page.GetByText("Only authenticated users can see this page");
        await Expect(deletedUser).ToHaveTextAsync("Only authenticated users can see this page");
    }

    [Test]
    public async Task UserCanCommentOnPostAndEditAndDeleteThatTheyComment()
    {
        
        await Page.GotoAsync("http://localhost:5273");
        var registerLocator = Page.GetByText("Register", new () {Exact = true});
        await Expect(registerLocator).ToHaveAttributeAsync("href", "/Identity/Account/Register");
        await registerLocator.ClickAsync();
        // Register
        await Expect(Page).ToHaveURLAsync("http://localhost:5273/Identity/Account/Register");
        
        var LoginLocator = Page.GetByRole(AriaRole.Textbox , new () { Name = "Email" });
        await LoginLocator.FillAsync(_testEmail);

        LoginLocator = Page.GetByRole(AriaRole.Textbox , new () { Name = "Password", Exact = true });
        await LoginLocator.FillAsync("john12");

        LoginLocator = Page.GetByRole(AriaRole.Textbox , new () { Name = "Confirm Password"});
        await LoginLocator.FillAsync("john12");

        var buttonLocator = Page.GetByRole(AriaRole.Button, new () { Name = "Register" });
        await buttonLocator.ClickAsync();

        //Confirm account

        var ConfirmLink = Page.GetByText("Click here to confirm your account");
        await ConfirmLink.ClickAsync();

        var Loginlink = Page.GetByText("Login");
        await Loginlink.ClickAsync();
        
        
        //Login 
        await Expect(Page).ToHaveURLAsync("http://localhost:5273/Identity/Account/Login");

        var LoginLink = Page.GetByRole(AriaRole.Link, new () { Name = "Login" });
        await LoginLink.ClickAsync();

        var LoginBox = Page.GetByRole(AriaRole.Textbox, new () { Name = "Email" });
        await LoginBox.FillAsync(_testEmail);

        LoginBox = Page.GetByRole(AriaRole.Textbox, new () { Name = "Password" });
        await LoginBox.FillAsync("john12");

        LoginLink = Page.GetByRole(AriaRole.Button, new () { Name = "Log in "});
        await LoginLink.ClickAsync();

        // Find a post to comment under and comment
        await Expect(Page).ToHaveURLAsync("http://localhost:5273");
        
        var PostLink = Page.GetByRole(AriaRole.Link, new () { Name = "View observation details" }).Nth(0);

        await PostLink.ClickAsync();

        var commentBox = Page.GetByRole(AriaRole.Textbox, new () { Name = "Comment" });
        await commentBox.FillAsync("This is a test comment");

        var commentButton = Page.GetByRole(AriaRole.Button, new () { Name = "Post comment" });
        await commentButton.ClickAsync();

        //Edit and delete the comment 

        var EditForm = Page.Locator("#CommentEdit");
        await EditForm.FillAsync("This was a test comment");

        var EditButton = Page.GetByRole(AriaRole.Button, new () { Name = "Edit Comment" });
        Page.Dialog += async (_, dialog) => {
            await dialog.AcceptAsync();
        };
        await EditButton.ClickAsync();

        var EditedText = Page.GetByText("This was a test comment");
        await Expect (EditedText).ToHaveTextAsync(new Regex ("Edited"));

        var deleteButton = Page.GetByRole(AriaRole.Button, new () { Name = "Delete Comment" });
        await deleteButton.ClickAsync();

        // Delete the user so the test passes on repeat
        var aboutmeLink = Page.GetByText("About Me"); 
        await Expect(aboutmeLink).ToHaveAttributeAsync("href",$"/About_Me/{_testEmail}"); 
        await aboutmeLink.ClickAsync();

        var deleteUser = Page.GetByText("Delete User");
        await deleteUser.ClickAsync();

        //Expect that the user is deleted

        var deletedUser = Page.GetByText("Only authenticated users can see this page");
        await Expect(deletedUser).ToHaveTextAsync("Only authenticated users can see this page");
    }

    [Test]
    public async Task UserCanEditTheirOwnTaxons()
    {
                
        await Page.GotoAsync("http://localhost:5273");
        var registerLocator = Page.GetByText("Register", new () {Exact = true});
        await Expect(registerLocator).ToHaveAttributeAsync("href", "/Identity/Account/Register");
        await registerLocator.ClickAsync();
        // Register
        await Expect(Page).ToHaveURLAsync("http://localhost:5273/Identity/Account/Register");
        
        var LoginLocator = Page.GetByRole(AriaRole.Textbox , new () { Name = "Email" });
        await LoginLocator.FillAsync(_testEmail);

        LoginLocator = Page.GetByRole(AriaRole.Textbox , new () { Name = "Password", Exact = true });
        await LoginLocator.FillAsync("john12");

        LoginLocator = Page.GetByRole(AriaRole.Textbox , new () { Name = "Confirm Password"});
        await LoginLocator.FillAsync("john12");

        var buttonLocator = Page.GetByRole(AriaRole.Button, new () { Name = "Register" });
        await buttonLocator.ClickAsync();

        //Confirm account

        var ConfirmLink = Page.GetByText("Click here to confirm your account");
        await ConfirmLink.ClickAsync();

        var Loginlink = Page.GetByText("Login");
        await Loginlink.ClickAsync();
        
        
        //Login 
        await Expect(Page).ToHaveURLAsync("http://localhost:5273/Identity/Account/Login");

        var LoginLink = Page.GetByRole(AriaRole.Link, new () { Name = "Login" });
        await LoginLink.ClickAsync();

        var LoginBox = Page.GetByRole(AriaRole.Textbox, new () { Name = "Email" });
        await LoginBox.FillAsync(_testEmail);

        LoginBox = Page.GetByRole(AriaRole.Textbox, new () { Name = "Password" });
        await LoginBox.FillAsync("john12");

        LoginLink = Page.GetByRole(AriaRole.Button, new () { Name = "Log in "});
        await LoginLink.ClickAsync();

        //Create post to put taxon on
        
        await Expect(Page).ToHaveURLAsync("http://localhost:5273");

        var PostBox = Page.GetByRole(AriaRole.Textbox, new () { Name = "Message" });
        await PostBox.FillAsync("I saw a Test!");

        PostBox = Page.GetByRole(AriaRole.Textbox, new () { Name = "Location" });
        await PostBox.FillAsync("ITU");

        var PostButton = Page.GetByRole(AriaRole.Button, new () { Name = "Post Observation" });
        await PostButton.ClickAsync();

        // Go to User profile and test post
        var UserLink = Page.GetByRole(AriaRole.Link, new () { Name = "My Observations" });
        await UserLink.ClickAsync();

        await Expect(Page).ToHaveURLAsync($"http://localhost:5273/{_testEmail}");

        //Got to post add taxon and edit it
        var PostLink = Page.GetByRole(AriaRole.Link, new () { Name = "View observation details" });
        await PostLink.ClickAsync();

        var TaxonForm = Page.GetByRole(AriaRole.Textbox, new () { Name = "Taxon" });
        await TaxonForm.FillAsync("Brun sule");

        var TaxonButton = Page.GetByRole(AriaRole.Button, new () { Name = "Post proposal" });
        await TaxonButton.ClickAsync();

        var Taxontext = Page.GetByText(new Regex("Brun sule"));
        await Expect(Taxontext).ToHaveTextAsync(new Regex("Brun sule"));

        var editForm = Page.Locator("#TaxonEdit"); 
        await editForm.ClickAsync();
        await editForm.FillAsync("FiskeHejre");

        var editButton = Page.GetByRole(AriaRole.Button, new () { Name = "Edit Taxon" }); 
        Page.Dialog += async (_, dialog) => {
            await dialog.AcceptAsync();
        };
        await editButton.ClickAsync();
        Taxontext = Page.GetByText("Fiskehejre");
        await Expect(Taxontext).ToHaveTextAsync(new Regex("Fiskehejre"));

        // Delete the user so the test passes on repeat
        var aboutmeLink = Page.GetByText("About Me"); 
        await Expect(aboutmeLink).ToHaveAttributeAsync("href",$"/About_Me/{_testEmail}"); 
        await aboutmeLink.ClickAsync();

        var deleteUser = Page.GetByText("Delete User");
        await deleteUser.ClickAsync();

        //Expect that the user is deleted

        var deletedUser = Page.GetByText("Only authenticated users can see this page");
        await Expect(deletedUser).ToHaveTextAsync("Only authenticated users can see this page");

    }

    [Test]
    public async Task YouCanFilterByTaxon()
    {
        await Page.GotoAsync("http://localhost:5273");

        var TaxonFilter = Page.GetByRole(AriaRole.Combobox);

        await TaxonFilter.SelectOptionAsync("Brun sule");

        await Expect(Page).ToHaveURLAsync("http://localhost:5273/?taxon=Brun+sule");

        var PostLink = Page.GetByRole(AriaRole.Link, new () { Name = "View observation details" }).Nth(0);

        await PostLink.ClickAsync();

        var Taxontext = Page.GetByText(new Regex("Brun sule"));
        await Expect(Taxontext).ToHaveTextAsync(new Regex("Brun sule"));
    }


    [TearDown]
    public async Task CleanUp()
    {
        _serverProcess.Kill(entireProcessTree: true);
        _serverProcess.Dispose();
    }
}