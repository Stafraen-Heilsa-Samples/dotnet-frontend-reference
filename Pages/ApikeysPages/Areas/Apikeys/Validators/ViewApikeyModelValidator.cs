using Directorate.Health.AuthorizationUI.Pages.Apikeys.Areas.Apikeys.PageModels.ViewApikey;
using Directorate.Health.AuthorizationUI.Pages.PagesShared.Enums;
using FluentValidation;

namespace Directorate.Health.AuthorizationUI.Pages.Apikeys.Areas.Apikeys.Validators;

/// <inheritdoc />
public class ViewApikeyModelValidator : AbstractValidator<ViewApikeyModel>
{
    /// <inheritdoc />
    public ViewApikeyModelValidator()
    {
        RuleFor(x => x.SelectedApikey)
            .NotNull();

        RuleFor(x => x.Action)
            .NotEmpty()
            .IsInEnum();

        RuleFor(x => x.SystemId)
            .NotEmpty()
            .WithMessage("A system must be selected.")
            .When(x => x.Action is ModelAction.Create or ModelAction.Edit);
    }
}
