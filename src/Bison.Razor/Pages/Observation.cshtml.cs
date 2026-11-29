using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Bison.Core.Models;
using Bison.Core.DTOs;
using Bison.Infrastructure.Services;
using System.ComponentModel.DataAnnotations;


namespace Bison.Razor.Pages;

public class ObservationModel : PageModel
{
    private readonly IObservationService _observationService;

    [BindProperty]
    [StringLength(100)]
    public string? Message { get; set; } = string.Empty;

    [BindProperty]
    [StringLength(100)]
    public string? Comment { get; set; } = string.Empty;

    [BindProperty]
    [StringLength(100)]
    public string? CommentEdit { get; set; } = string.Empty;
    [BindProperty]
    public bool DeleteComment { get; set; }

    [BindProperty]
    public int CommentId { get; set; }

    [BindProperty]
    [StringLength(25)]
    public string? TaxonEdit { get; set; } = string.Empty;
    [BindProperty]
    [StringLength(100)]
    public string? EditPost { get; set; } = string.Empty;

    [BindProperty]
    public bool DeletePost { get; set; }

    [BindProperty]
    public int ObservationId { get; set; }

    public PostDTO Observation { get; private set; } = null!;
    public List<CommentDTO> Comments { get; private set; } = [];
    public TaxonDTO? _Taxon;

    public ObservationModel(IObservationService observationService)
    {
        _observationService = observationService;
    }
    public IActionResult OnGet(int id)
    {
        var observation = _observationService.GetObservation(id);
        if (observation is null)
        {
            return NotFound();
        }
        Observation = observation;
        Comments = _observationService.GetCommentsForObservation(id);
        _Taxon = _observationService.GetTaxonForObservation(id);
        return Page();
    }
    public IActionResult OnPost(int id)
    {
        if (User.Identity?.IsAuthenticated != true)
            return Challenge();

        if (DeletePost)
        {
            _observationService.PostDelete(User.Identity.Name!, DeletePost, ObservationId);
            return RedirectToPage("/Public");
        }
        if (DeleteComment)
        {
            _observationService.DeleteComment(User.Identity.Name!, DeleteComment, CommentId);
        }

        if (!ModelState.IsValid)
            return RedirectToPage();


        if (string.IsNullOrWhiteSpace(Message) &&
            string.IsNullOrWhiteSpace(Comment) &&
            string.IsNullOrWhiteSpace(CommentEdit) &&
            string.IsNullOrWhiteSpace(TaxonEdit) &&
            string.IsNullOrWhiteSpace(EditPost))
        {
            ModelState.AddModelError(string.Empty, "Enter a taxon or comment.");

            return RedirectToPage();
        }
        if (!string.IsNullOrWhiteSpace(Message)) _observationService.StoreProposal(id, Message);

        if (!string.IsNullOrWhiteSpace(Comment)) _observationService.StoreComment(User.Identity.Name!, Comment, id);

        if (!string.IsNullOrWhiteSpace(CommentEdit)) _observationService.EditComment(User.Identity.Name!, CommentEdit, CommentId);

        if (!string.IsNullOrWhiteSpace(TaxonEdit))
            _observationService.EditTaxon(User.Identity.Name!, TaxonEdit, id);

        if (!string.IsNullOrWhiteSpace(EditPost)) _observationService.EditPost(User.Identity.Name!, EditPost, ObservationId);

        return RedirectToPage();
    }
}
