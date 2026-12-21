using Bison.Core.DTOs;
using Bison.Core.Models;

namespace Bison.Infrastructure.Repositories;

public interface IPostRepository
{
    public List<PostDTO> GetObservations(int page);

    public PostDTO GetObservation(int id);

    public List<PostDTO> GetObservationsFromAuthor(string author, int page);
     public Author GetAuthor(string author);

    public void StoreObservation(string author, string message, string location, string? imageUrl, string? imageLicense);
    public List<CommentDTO> GetCommentsForObservation(int Id);
    public List<CommentDTO> GetCommentsFromAuthor(string Author);
    public TaxonDTO? GetTaxonForObservation(int Id);
    public List<ProposalDTO> GetProposalsForObservation(int id);
    public void DeleteObservationsFromAuthor(string Author);
    public void StoreComment(string author, string message, int Oid);
    public List<ProposalDTO> GetProposalsFromAuthor(string Author);
    public void EditComment(string author, string message, int commentId);
    public void DeleteComment(string User, bool DeleteComment, int CommentId);
    public void EditTaxon(string author, string new_taxon, int observationId);
    public void EditProposal(string author, string new_taxon, int proposalId);
    public void StoreProposal(string author, int id, string DanishVernacularName);
    public void DeleteCommentsFromAuthor(string author);
    public void DeleteAuthor(string author);
    public void EditPost(string User, string PostEdit, int PostId);
    public void PostDelete(string author, bool DeletePost, int ObservationId);
    public void AnonimisizeAuthor(string author);

}