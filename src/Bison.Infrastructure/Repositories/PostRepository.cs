using Bison.Core.DTOs;
using Bison.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Bison.Infrastructure.Repositories;

public class PostRepository : IPostRepository
{
    DTOHelper helper = new DTOHelper();
    private readonly BisonDBContext _context;

    public PostRepository(BisonDBContext context) => _context = context;
    public List<PostDTO> GetObservations(int page)
    {
        var DTOList = new List<PostDTO>();

        var skip = (Math.Max(page, 1) - 1) * 32;
        var obs = _context.Observations
          .Include(observation => observation.Author)
          .Skip(skip)
          .Take(32)
          .ToList();

        foreach (Observation observation in obs)
        {
            var temp = helper.createPostDTO(observation.Text,observation.Location, observation.Author.UserName.ToString(),
            observation.Timestamp.ToString(), observation.Id, observation.ImageUrl, observation.ImageLicense, observation.Edited);
            DTOList.Add(temp);
        }

        return DTOList;
    }
    public List<CommentDTO> GetCommentsFromAuthor(string author)
    {
        var commentDTOs = new List<CommentDTO>();
        var com = _context.Comments
        .Include(comment => comment.Author)
        .Where(comment => comment.Author.UserName == author);
        foreach (Comment comment in com)
        {
            var temp = helper.createCommentDTO(comment.Text, comment.Id, comment.Author.UserName, comment.Timestamp.ToString(), comment.Edited);
            commentDTOs.Add(temp);
        }
        return commentDTOs;
    }
    public void DeleteAuthor(string autho)
    {
        var auth = _context.Authors;
        var Author = _context.Authors.FirstOrDefault(candidate => candidate.UserName == autho);
        if (Author is not null) _context.Remove(Author);
        _context.SaveChanges();
    }
    public void AnonimisizeAuthor(string author)
    {
        var authors = _context.Authors;
        var proposals=_context.Proposals
        .Include(proposal=> proposal.Author)
        .Where(proposal=>proposal.Author.UserName==author);
        var obs = _context.Observations
        .Include(observation => observation.Author)
        .Where(observation => observation.Author.UserName == author);
        var coms = _context.Comments
        .Include(comment => comment.Author)
        .Where(comment => comment.Author.UserName == author);
        Author AnonymousAuthor = new Author();
        foreach (Author author1 in authors)
        {
            if (author1.UserName == "anonymous")
            {
                AnonymousAuthor = author1;
                break;
            }
        }
        if (AnonymousAuthor.UserName == null)
        {
            AnonymousAuthor.UserName = "anonymous";
        }
        foreach (Proposal proposal in proposals)
        {
            if (proposal.Author.UserName == author)
            {
                proposal.Author= AnonymousAuthor;
            }
        }
        foreach (Observation ob in obs)
        {
            if (ob.Author.UserName == author)
            {
                ob.Author = AnonymousAuthor;
            }
        }
        foreach (Comment com in coms)
        {
            if (com.Author.UserName == author)
            {
                com.Author = AnonymousAuthor;
            }
        }
        
        _context.SaveChanges();
    }


    public PostDTO? GetObservation(int id)
    {
        var obs = _context.Observations
           .Include(observation => observation.Author)
           .FirstOrDefault(observation => observation.Id == id);

        if (obs == null) return null;
        var temp = helper.createPostDTO(obs.Text,obs.Location, obs.Author.UserName.ToString(), obs.Timestamp.ToString(), obs.Id, obs.ImageUrl, obs.ImageLicense, obs.Edited);
        return temp;
    }
    public List<PostDTO> GetObservationsFromAuthor(string author, int page)
    {
        var DTOList = new List<PostDTO>();
        var skip = (Math.Max(page, 1) - 1) * 32;
        var obs = _context.Observations
            .Include(observation => observation.Author)
            .Where(observation => observation.Author.UserName == author)
            .Skip(skip)
            .Take(32)
            .ToList();
        foreach (Observation observation in obs)
        {
            var temp = helper.createPostDTO(observation.Text,observation.Location, observation.Author.UserName.ToString(),
            observation.Timestamp.ToString(), observation.Id, observation.ImageUrl, observation.ImageLicense, observation.Edited);
            DTOList.Add(temp);
        }
        return DTOList;
    }
    public void StoreComment(string author, string message, int Oid)
    {
        var postAuthor = _context.Authors.FirstOrDefault(candidate => candidate.UserName == author);
        if (postAuthor is null)
        {
            postAuthor = new Author { UserName = author, Email = string.Empty };
            _context.Authors.Add(postAuthor);
        }
        Observation? observation = _context.Observations.FirstOrDefault(candidate => candidate.Id == Oid);
        _context.Comments.Add(new Bison.Core.Models.Comment
        {
            Observation = observation,
            Author = postAuthor,
            Text = message,
            Timestamp = DateTime.UtcNow
        }
        );
        if (postAuthor.UserName != null) _context.SaveChanges();
    }
    public List<ProposalDTO> GetProposalsFromAuthor(string Author)
    {
       return _context.Proposals
            .Include(proposal => proposal.Author)
            .Include(proposal => proposal.taxon)
            .Where(proposal => proposal.Author.UserName == Author)
            .OrderBy(proposal => proposal.Timestamp)
            .Select(proposal => helper.createProposalDTO(proposal.Author.UserName, proposal.Id, proposal.taxon.DanishVernacularName, proposal.Timestamp.ToString())).ToList();
    }

    public void StoreObservation(string author, string message, string location, string? imageUrl, string? imageLicense)
    {

        var postAuthor = _context.Authors.FirstOrDefault(candidate => candidate.UserName == author);
        if (postAuthor is null)
        {
            postAuthor = new Author { UserName = author, Email = string.Empty };
            _context.Authors.Add(postAuthor);
        }
        _context.Observations.Add(new Bison.Core.Models.Observation
        {
            Author = postAuthor,
            Text = message,
            Timestamp = DateTime.UtcNow,
            Location = location,
            ImageUrl = imageUrl,
            ImageLicense = imageLicense
        });
        _context.SaveChanges();

    }
    public void DeleteCommentsFromAuthor(string author)
    {
        var coms = _context.Comments
            .Include(comment => comment.Author)
            .Where(comment => comment.Author.UserName == author);
        foreach (Comment com in coms)
        {
            if (com.Author.UserName.ToString() == author) _context.Remove(com);
        }
        _context.SaveChanges();
    }
    public void DeleteObservationsFromAuthor(string author)
    {
        var obs = _context.Observations
            .Include(observation => observation.Author)
            .Where(observation => observation.Author.UserName == author);
        foreach (Observation ob in obs)
        {
            if (ob.Author.UserName.ToString() == author)
            {
                PostDelete(author, true, ob.Id);
            }
        }
        _context.SaveChanges();
    }
    public void StoreProposal(string author, int id, string danishVernacularName)
    {
        Observation? observation = _context.Observations.FirstOrDefault(candidate => candidate.Id == id);
        Taxon? taxon = _context.taxons
            .FirstOrDefault(candidate => candidate.DanishVernacularName.ToLower() == danishVernacularName.ToLower());
        if (observation is null || taxon is null) return;
        Author proposalAuthor = _context.Authors.FirstOrDefault(candidate => candidate.UserName == author);
        if (proposalAuthor is null)
        {
            proposalAuthor = new Author { UserName = author, Email = string.Empty };
            _context.Authors.Add(proposalAuthor);
        }
        if (observation.Author == proposalAuthor)
        {
            observation.Taxon = taxon;
        }
        else
        {
            _context.Proposals.Add(new Proposal
            {
                Observation = observation,
                Author = proposalAuthor,
                taxon = taxon,
                Text = taxon.DanishVernacularName,
                Timestamp = DateTime.UtcNow
            });
        }
        _context.SaveChanges();
    }
    public List<CommentDTO> GetCommentsForObservation(int Id)
    {
        var DTOList = new List<CommentDTO>();
        var obs = _context.Observations
           .Include(observation => observation.Author)
           .Include(observation => observation.Comments)
           .ThenInclude(comment => comment.Author)
           .FirstOrDefault(observation => observation.Id == Id);

        if (obs == null) return DTOList;
        var coms = _context.Comments
        .Include(Comment => Comment.Author)
        .Where(Comment => Comment.Observation == obs);

        foreach (Comment comment in coms)
        {
            var temp = helper.createCommentDTO(comment.Text, comment.Id, comment.Author.UserName, comment.Timestamp.ToString(), comment.Edited);
            DTOList.Add(temp);

        }
        return DTOList;
    }

    public TaxonDTO? GetTaxonForObservation(int Id)
    {
        var obs = _context.Observations
           .Include(observation => observation.Author)
           .Include(observation => observation.Taxon)
           .FirstOrDefault(observation => observation.Id == Id);

        if (obs == null || obs.Taxon == null) return null;
        var temp = helper.createTaxonDTO(obs.Taxon.TaxonId,
        obs.Taxon.DanishVernacularName);
        return temp;
    }
    public List<ProposalDTO> GetProposalsForObservation(int id)
    {
        return _context.Proposals
            .Include(proposal => proposal.Author)
            .Include(proposal => proposal.taxon)
            .Where(proposal => proposal.Observation.Id == id)
            .OrderBy(proposal => proposal.Timestamp)
            .Select(proposal => helper.createProposalDTO(proposal.Author.UserName, proposal.Id, proposal.taxon.DanishVernacularName, proposal.Timestamp.ToString())).ToList();
    }
    public void EditComment(string author, string message, int commentId)
    {
        Comment? com = _context.Comments
            .FirstOrDefault(candidate => candidate.Id == commentId && candidate.Author.UserName == author);
        if (com is null) return;

        com.Text = message;
        com.Edited = true;
        _context.SaveChanges();
    }
    public void DeleteComment(string User, bool DeleteComment, int CommentId)
    {
        if (!DeleteComment) return;

        Comment? com = _context.Comments
            .FirstOrDefault(candidate => candidate.Id == CommentId && candidate.Author.UserName == User);
        if (com is null) return;

        _context.Comments.Remove(com);
        _context.SaveChanges();
    }
    public void EditTaxon(string author, string new_taxon, int observationId)
    {
        if (string.IsNullOrWhiteSpace(new_taxon)) return;

        Observation? observation = _context.Observations
            .FirstOrDefault(candidate => candidate.Id == observationId && candidate.Author.UserName == author);
        Taxon? taxon = _context.taxons
            .FirstOrDefault(candidate => candidate.DanishVernacularName.ToLower() == new_taxon.Trim().ToLower());
        if (observation is null || taxon is null) return;

        observation.Taxon = taxon;
        _context.SaveChanges();
    }

    public void EditProposal(string author, string new_taxon, int proposalId)
    {
        if (string.IsNullOrWhiteSpace(new_taxon)) return;

        Proposal? proposal = _context.Proposals
            .Include(candidate => candidate.Author)
            .Include(candidate => candidate.Observation)
                .ThenInclude(observation => observation.Proposals)
                    .ThenInclude(proposal => proposal.Author)
            .FirstOrDefault(candidate => candidate.Id == proposalId && candidate.Author.UserName == author);
        Taxon? taxon = _context.taxons
            .FirstOrDefault(candidate => candidate.DanishVernacularName.ToLower() == new_taxon.Trim().ToLower());
        if (proposal is null || taxon is null) return;
        foreach (Proposal prop in proposal.Observation.Proposals)
        {
            if (prop == proposal) continue;
            else if (prop.Author == proposal.Author && prop.taxon == taxon) return;
        }

        proposal.taxon = taxon;
        proposal.Text = taxon.DanishVernacularName;
        _context.SaveChanges();
    }

    public void EditPost(string User, string PostEdit, int PostId)
    {
        Observation? observation = _context.Observations
            .FirstOrDefault(candidate => candidate.Id == PostId && candidate.Author.UserName == User);
        if (observation is null) return;

        observation.Text = PostEdit;
        observation.Edited = true;
        _context.SaveChanges();
    }
    public Author GetAuthor(string author)
    {
        var UserAuthor = _context.Authors.FirstOrDefault(candidate => candidate.UserName == author);
        return UserAuthor;
    }
    public void PostDelete(string User, bool DeletePost, int ObservationId)
    {
        if (!DeletePost) return;

        Observation? observation = _context.Observations
            .FirstOrDefault(candidate => candidate.Id == ObservationId && candidate.Author.UserName == User);
        if (observation is null) return;

        foreach (Comment com in observation.Comments) _context.Comments.Remove(com);
        Taxon? tax = observation.Taxon;
        if (tax is not null) _context.taxons.Remove(tax);

        _context.Observations.Remove(observation);
        _context.SaveChanges();
    }
}
