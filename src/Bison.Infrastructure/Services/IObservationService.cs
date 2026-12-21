using Bison.Core.DTOs;
using Bison.Core.Models;

namespace Bison.Infrastructure.Services;

public interface IObservationService
{
    public List<CommentDTO> GetCommentsFromAuthor(string Author);

    List<PostDTO> GetObservations(int page);
    PostDTO? GetObservation(int id);
    List<PostDTO> GetObservationsFromAuthor(string author, int page);
    void StoreObservation(string author, string message, string location, string? imageUrl, string? imageLicense);
    List<CommentDTO> GetCommentsForObservation(int id);
    TaxonDTO? GetTaxonForObservation(int Id);
    List<ProposalDTO> GetProposalsForObservation(int id);
    void StoreComment(string author, string message, int observationId);
    void EditComment(string author, string message, int commentId);
    public void DeleteComment(string User, bool DeleteComment, int CommentId);
    void EditTaxon(string author, string new_taxon, int observationId);
    void EditProposal(string author, string new_taxon, int proposalId);
    void StoreProposal(string author, int id, string DanishVernacularName);
    public void DeleteObservationsFromAuthor(String Author);
    public void DeleteCommentsFromAuthor(string author);
    public void DeleteAuthor(string author);
    public void EditPost(string user, string EditPost, int PostId);
    public void PostDelete(string author, bool DeletePost, int ObservationId);
    public void AnonimisizeAuthor(string author);
    public List<ProposalDTO> GetProposalsFromAuthor(string Author);

    public Author GetAuthor(string Author);
}
