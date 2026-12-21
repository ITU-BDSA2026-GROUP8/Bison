---
title: Bison report
header-includes: |
  \usepackage{graphicx}
  \setkeys{Gin}{width=\linewidth,height=0.8\textheight,keepaspectratio}
---
- Jacob Mejdal Jensen: jmej@itu.dk: github: @jacobmejdal
- Jens Martin Bennekou: jmbe@itu.dk: github @flopmann 
- Jens Sebastian Groenen Sanderhoff: jenss@itu.dk: github @jssanderhoff
- Johan Santiago Sejr Becht: johbe@itu.dk: github @Santiag007
- Johannes Rolin Stenberg: rojs@itu.dk: github @johannesst04

# Bison report
https://github.com/ITU-BDSA2026-GROUP8/Bison/tree/master

## Table of content

\newpage
\tableofcontents
\newpage


## Design and Architecture

### Domain model
Our domain model consists of one folder, ```Models```, from the ```Bison.Core``` folder. It holds six classes: ```Author.cs```, ```Comment.cs```, ```Observation.cs```, ```Post.cs```, ```Proposal.cs``` and ```Taxon.cs``` *(Figure 1)*.
`Post` is an abstract class for users writing and has the following fields,
```
public abstract class Post
{
    public int Id { get; set; }
    public string Text { get; set; }
    public DateTime Timestamp { get; set; }
    public Author Author { get; set; }
    public string? ImageUrl {get; set; }
    public string? ImageLicense { get; set; }
    public bool Edited {get;set;} = false;
}
```
.Three classes inherit `Post`:
1. ```Observation```, which contains 4 fields, Location, Taxon, Proposals and Comments.
2. ```Comment```, which has one field, Observation.
3. ```Proposal```, which has 2 fields, Observation and taxon.

The ```Author``` class is the user. It inherits IdentityUser from the ```Microsoft.AspNetCore.Identity```, library and has one field, ```Post```, being a list of its Posts.
The ```Taxon``` class represents different species. Taxa form a tree through parent to children, and ```IsSubTaxon``` checks whether a taxon lies under another. The tree is used for taxon filter.

![alt text](images/domain-model.png)
*Figure 1: The classes of the domain model and their relations.*



### Architecture in the small

Our Bison application follows the onion architecture *(Figure 2)*. The solution consists of three source projects and four test projects. Dependencies point inwards only,
1. ```Bison.Razor``` depends on 
2. ```Bison.Infrastructure```, which depends on 
3. ```Bison.Core```, which then does not depend on any other project, and is where core code and data is executed.

![alt text](images/Architecture.png)

*Figure 2: The layers of Bison and which code resides in each layer.*

- ```Bison.Core``` contains the domain models from the previous section and the DTOs ```PostDTO```, ```CommentDTO```, ```TaxonDTO``` and ```ProposalDTO``` that carry data between layers.
- ```Bison.Infrastructure``` contains everything that depends on technology: the repositories, the services, ```BisonDBContext``` with migrations and seeding, DbInitializer for initial data, and the verified Dafny taxon filter.
- ```Bison.Razor``` *(web layer)* contains ```Program.cs```(the program that runs the app), the Razor pages with their page models, static files and app settings. Pages only use the service interfaces, then goes through the onion architecture.
- ```Test``` contains a mix of unit, intergration and end to end tests. It is the unit and integration tests that use the dependencies since our end to end tests are playwright tests.



### Architecture of deployed application

Bison is deployed to Azure App Service. Figure 3 shows how the deployed application is structured.
![alt text](images/deployment.png)
*Figure 3: Deployment diagram of Bison.*

Users browser sends a HTTPS request to our Azure web app, that runs in Azure App Service. The web app contains the deployed code ```Bison.Core``` ```Bison.Infrastructure``` ```Bison.Razor``` as well as its own version of our SQLite database file```Bison.db```. The webapp reads and writes data through EF Core in ```Bison.db```. Login uses GitHub OAuth, which redirects the browser to GitHub, and the web app communicates with GitHub over HTTPS to complete the login.


### User activities 
All Users start on the starting page `Public`, where the first 32 posts can be seen. Here users can,
- press the “next page” or “previous page” buttons or change the url with `?page=`, to change shown posts, even on pages without posts.
- Filter posts depending on Taxa that the posts author set for their observation. 
- Press on a username or add the username to the url to go to the `User Timeline` page for the chosen user. 
- Press the “see observation details”  button or add to the url `/ob/` with the post’s id to open the “observation” page for the chosen post.

All options can be found in figure 4. 
![alt text](images/non-authorized%20user.png)
*Figure 4: Use case diagram of non authorized user.*


Users are also able to login and register an account. After logging in, users can post posts, comments, proposals, as well as edit or delete their posted data. Logged in users can press “My Observations.” to go to the `User Timeline` page for their own posts. 
The author can change the taxon on their posts, but they cannot submit proposals on them. 
Authenticated users are able to,
- Make posts
- Comment on all posts 
- Make proposals on posts that are not their own. 
- Press the “About Me” button or add to the url `/About_Me/` followed by their username to go to their `AboutMe` page. There they can press Delete User Button to delete their account and all their data, this will trigger a confirm pop-up. 

The options for an authorized user can be seen in figure 5. 
![alt text](images/Authorized%20user.png)
*Figure 5: Use case diagram of authorized user.*



### Sequence of functionality
In the following sequence diagram, the flow of messages and data is visualized. It shows methods and processes used, in the request, accessing the website.
![alt text](images/Sequence%20Diagram1.jpg)
*Figure 6: Flow of messages and data for an unauthorized user to get public observations.*

### Own feature
Our feature is Edit and deletion of Users specific data. The way it works is when a user has posted some kind of data, a proposal, comment, or post, then that same user can edit or delete that data by the press of a button.  Only the Users own data may be changed by them. The buttons are therefore also only shown to those users, and the buttons use the confirm function on a onclick event, which activates a confirmation pop-up. 
The Data is sent through the onion architecture into the PostRepository and simple data is sent back up only by `RedirectToPage()` from the `Observation.cshtml.cs` file.
If an edit has occurred, then there will be a message saying *Edited* next to the data. For this to be shown, a field of boolean type  was added for our database models.
The feature follows the same CI/CD as the rest of the program, where only pushed changes on our master branch will be deployed.
Implementing the feature was done following the same development process, that was followed throughout the project,
1. Firstly before work on code starts an issue with relevant sub issues were created
2. Then group members will assign themselves to issues they will work on
3. From this point a group-member will create a sepperate branch where work on the code will start
4. When code is commited by more than one group-member, then it will end with `co-authored-by:`, which can be viewed with the command, `git shortlog -sne --group=trailer:co-authored-by`.
5. When changes are done (idealy within a day to follow trunc based development), then a pull request will be made. The pull request(PR) will have checks that has to pass for the PR to be accepted. The checks ensures the following works,
    1. dotnet build
    2. dotnet test
    3. dafny test
6. A sepperate group-member will ensure that the PR is compatible with the master branch and then merge the PR.
7. The same group-member will then delete the sepperate branch, and if relevant done issue(s) are not closed in the PR message, then that same group-member will do so.

## Process

### Build, test, release, and deployment

We have 3 main workflows ilustrated in the 3 acitvity diagrams. 

The first diagram *(figure 7)*, shows our workflow when we try to push onto master or merge pull requests to master. 

The workflow starts with running dotnet restore and then dotnet build. If both succeed, then it starts the test process by installing playwright browsers for our end to end tests. After that the tests are run the workflow reads the client id and secret from the github organisation connected to the repository. If the tests passed, then it will deploy if we push from master, or if the process was started because of pull request merge. The deployment can be seen in more detail in *figure 8*.
![alt text](images/Build%20and%20test.png)
*Figure: 7 Build and test of Bison*

The deployment *(figure 8)* is what lies under the rake symbol. Deployment starts with checkout to copy the code from the github repository to the ubuntu virtual machine. There it then sets up DOTNET Core, dotnet build, and then it publishes. After the workflow has published, it then uploads the resulting folders used in the deployment. In the deployment it downloads the folder and then deploys that to Azure. 

![alt text](images/Deploy.png)
*Figure 8: Deployment of Bison to Azure*


The realease for Bison works in much the same way as the deployment but instead, of downloading the artifacts to deploy them it just zip the aritfacts and uploads them for users to download. These steps can be seen in *figure 9*. The Zip step shown is actually zipping 3 times for different operating system in this case Windows, macOSn and Linux. 
![alt text](images/Release.png)
*Figure 9: The activity diagram of releasing Bison*



### Team work
![alt text] (images/Project_board.png)
*Figure 10: The Project Board of our Bison project*

There is some part of the code we wanted to improve. These parts are still up as issues and are the following,
- A feature to change a user’s username 
- Fixing the timestamp for proposals to not show nano seconds
- Adding a drop down menu for chosing a taxon or proposal
- Adding a dropd down menu for pagination

In the beginning of each week a member of the group would read the description of the week's project and a new chosen group-member would make github issues. From there we would split up and work either individually or in pair programming. We had a scheduled meeting every wednesday, and friday, where we spent most of the time working together. We mostly used trunk-based development where a feature would be made and then added to the master branch when a stable version was achieved. When a change was ready to be pulled into the master branch a pull request would be made. A member of the group would then review the request and if no tests failed and if there was no detected errors in the request, then the pull request would be merged into master. The issue would be closed when all requirements were met.


### How to make it work locally
To run the program locally, you must follow these steps
- Clone our Bison github repository, by writing in the terminal, ```git clone https://github.com/ITU-BDSA2026-GROUP8/Bison.git```, followed by ```cd Bison``` to enter the root folder.


After you have cloned the repository you need to setup a OAuth app on github. To do this 
- go to your profile, settings and then developer settings. 
- In developer settings create an OAuth app, the homepage url should be ``` http://localhost:5273 ```. 
- Then generate a clientId and Clientsecret. 
- Then copy the clientId and the following command in the root of the project
```dotnet user-secrets set "Authentication:GitHub:ClientId" "<your client id>" ```.
- Thereafter with the the clientsecret run this command 
```dotnet user-secrets set "Authentication:GitHub:ClientSecret" "<your client secret>"```.
- You can confirm that they were set with this command 
```dotnet user-secrets list```

From there the program can be run in 2 ways, both require the terminal to have dotnet 8. 
The first way is if the terminal has ```Make``` installed, where to run the program locally we have created a Makefile, which can execute all commands from the root folder ```Bison```. 
- To run the program on local hosting, use the command ```make run``` from the root folder `Bison`, which executes ```dotnet run --project src/Bison.Razor/Bison.Razor.csproj```. 

When this is run the app run will on the port ```localhost:5273```. 
- If Make is not installed, then ```dotnet run --project src/Bison.Razor/Bison.Razor.csproj``` should be used instead. 


### How to run test suite locally
To run the tests locally we use the same make file where we can run all the tests from the root folder with ```make test```, the command executes dotnet test. If we want to test a specific set of tests we use dotnet test, with the relative path to the folder containing the tests we want to run.

In the project we have 4 different folders in the test folder. We have our Bison.Post tests which is our unit tests for our DTO's, they check that DTO's made using our helper class ```DTOHelper``` have the correct information. 

We have our Bison.Razor tests, that have 2 different test classes, the first one tests that our filter service works as expected. The other one checks that we are protected agains attempts of cross-site scripting.


The third folder holds our integration tests for the observation service. The tests cover all relevant methdos from storing an observation to deleting a user. 

The final folder contains our playwright tests. The tests cover common user activity like login onto Bison and making post or clicking to the next page. 

## Ethics

### License
Bison is released with the MIT License. It allows others to use our code, as long as copyright is included. We chose it because it is easier for us to understand. The full text is in the LICENSE file in our repository.


### LLMs
For this project we used some different LLM's, Copilot and Claude. 
LLM's were used in mixed ways across our project group. They were mostly used to support the development. Their use was mainly finding and explaining different errors, features and tasks. In such cases they helped in gaining a greater understanding of systems we were not yet familiar with like Microsoft Azure or playwright.
The limited times LLM's created generated code, was to create guidelines to help a solution along. Generated code was never the end code, but setup for the end result.
The LLM's was useful in the sense that it helped getting over problems that felt like harsher roadbumps and when we were not able to contact a TA quickly, LLM's were useful to get a greater understanding of the project as a whole. LLM's sped up the process in using systems we were unfamliar with, for writing code it is hard to say whether or not LLM's sped up the process, as we rarely used them to generate code.