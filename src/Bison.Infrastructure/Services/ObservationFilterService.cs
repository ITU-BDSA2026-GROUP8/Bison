using Bison.Core.DTOs;
using Bison.Infrastructure.Repositories;

namespace Bison.Infrastructure.Services;

public class ObservationFilterService : IObservationFilterService
{
    private readonly IFilterRepository _repository;

    public ObservationFilterService(IFilterRepository repository)
    {
        _repository = repository;
    }

    public List<PostDTO> GetObservationsByTaxon(string taxonName) =>
        _repository.GetObservationsByTaxon(taxonName);

    public List<string> GetTaxonNames() =>
        _repository.GetTaxonNames();
}