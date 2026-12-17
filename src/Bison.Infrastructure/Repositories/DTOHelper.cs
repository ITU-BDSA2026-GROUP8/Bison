using Bison.Core.DTOs;
using Bison.Core.Models;


namespace Bison.Infrastructure.Repositories;

public class DTOHelper
{
    public PostDTO createPostDTO(string text,string location, Author author, DateTime timeStamp, int id, string? imageUrl, string? imageLicense, bool Edited)
    {
        var DTO = new PostDTO();
        DTO.Location=location;
        DTO.Author = author;
        DTO.Text = text;
        DTO.Timestamp = timeStamp;
        DTO.Id = id;
        DTO.ImageUrl = imageUrl;
        DTO.ImageLicense = imageLicense;
        DTO.Edited = Edited;
        return DTO;
    }

    public CommentDTO createCommentDTO(string text, int Id, string author, string timeStamp, bool Edited)
    {
        var CDTO = new CommentDTO();
        CDTO.Text = text;
        CDTO.Id = Id;
        CDTO.Author = author;
        CDTO.TimeStamp = timeStamp;
        CDTO.Edited = Edited;
        return CDTO;
    }

    public TaxonDTO createTaxonDTO(string TaxonId, string DanishVernacularName)
    {
        var TDTO = new TaxonDTO();
        TDTO.TaxonId = TaxonId;
        TDTO.DanishVernacularName = DanishVernacularName;
        return TDTO;
    }
    public ProposalDTO createProposalDTO(string author, int id, string danishVernacularName, string timeStamp)
    {
        var PDTO = new ProposalDTO();
        PDTO.Id = id;
        PDTO.DanishVernacularName = danishVernacularName;
        PDTO.Author = author;
        PDTO.TimeStamp = timeStamp;
        return PDTO;
    }
}

