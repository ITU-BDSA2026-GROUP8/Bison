using Bison.Core.DTOs;

namespace Bison.Infrastructure.Repositories;

public interface IFilterRepository
{
    List<PostDTO> GetObservationsByTaxon(string taxonName);
    List<string> GetTaxonNames();
}