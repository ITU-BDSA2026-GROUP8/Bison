
using Bison.Core.DTOs;
using Bison.Core.Models;
using Bison.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore.Query;

namespace Bison.Infrastructure.Services;

public class ObservationService : IObservationService
{
    private readonly IPostRepository _repo;

    public ObservationService(IPostRepository postRepository) { _repo = postRepository; }

    public List<PostDTO> GetObservations(int page)
    {
        return _repo.GetObservations(page);
    }
    public void DeleteObservationsFromAuthor(String Author)
    {
        _repo.DeleteObservationsFromAuthor(Author);
    }
    public void AnonimisizeAuthor(string author)
    {
        _repo.AnonimisizeAuthor(author);
    }

    public PostDTO? GetObservation(int id)
    {
        return _repo.GetObservation(id);
    }

    public List<PostDTO> GetObservationsFromAuthor(string author, int page)
    {
        return _repo.GetObservationsFromAuthor(author, page);
    }
    public List<CommentDTO> GetCommentsFromAuthor(string Author)
    {
        return _repo.GetCommentsFromAuthor(Author);
    }

    public void StoreObservation(string author, string message, string location, string? imageUrl, string? imageLicense)
    {
        _repo.StoreObservation(author, message, location, imageUrl, imageLicense);
    }
    public void DeleteCommentsFromAuthor(string author)
    {
        _repo.DeleteCommentsFromAuthor(author);
    }
    public List<ProposalDTO> GetProposalsFromAuthor(string Author)
    {
        return _repo.GetProposalsFromAuthor(Author);
    }
    public Author GetAuthor(string author)
    {
        return _repo.GetAuthor(author);
    }


    public List<CommentDTO> GetCommentsForObservation(int id)
    {
        return _repo.GetCommentsForObservation(id);
    }
    public void DeleteAuthor(string author)
    {
        _repo.DeleteAuthor(author);
    }


    public TaxonDTO? GetTaxonForObservation(int Id)
    {
        return _repo.GetTaxonForObservation(Id);
    }
    public List<ProposalDTO> GetProposalsForObservation(int id)
    {
        return _repo.GetProposalsForObservation(id);
    }
    public void StoreProposal(string author, int id, string DanishVernacularName)
    {
        _repo.StoreProposal(author, id, DanishVernacularName);
    }
    public void StoreComment(string author, string message, int Oid)
    {
        _repo.StoreComment(author, message, Oid);
    }

    public void EditComment(string author, string message, int commentId)
    {
        _repo.EditComment(author, message, commentId);
    }
    public void DeleteComment(string User, bool DeleteComment, int CommentId)
    {
        _repo.DeleteComment(User, DeleteComment, CommentId);
    }

    public void EditTaxon(string author, string new_taxon, int observationId)
    {
        _repo.EditTaxon(author, new_taxon, observationId);
    }
    public void EditProposal(string author, string new_taxon, int proposalId)
    {
        _repo.EditProposal(author, new_taxon, proposalId);
    }
    public void EditPost(string User, string PostEdit, int PostId)
    {
        _repo.EditPost(User, PostEdit, PostId);
    }
    public void PostDelete(string author, bool DeletePost, int ObservationId)
    {
        _repo.PostDelete(author, DeletePost, ObservationId);
    }
}