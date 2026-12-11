namespace dotnetbackendsql.Application.SampleItems.Validators;

/// <summary>
/// Validates <see cref="CreateSampleItemRequest"/> inputs against domain length and presence constraints.
/// </summary>
public sealed class CreateSampleItemRequestValidator : AbstractValidator<CreateSampleItemRequest>
{
    /// <summary>
    /// Initializes validation rules for sample item creation requests.
    /// </summary>
    public CreateSampleItemRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage(SampleItemMessages.NameRequired)
            .MaximumLength(SampleItemDomainConstants.NameMaxLength)
            .WithMessage(SampleItemMessages.NameMaxLength);

        RuleFor(x => x.Description)
            .MaximumLength(SampleItemDomainConstants.DescriptionMaxLength)
            .WithMessage(SampleItemMessages.DescriptionMaxLength)
            .When(x => x.Description is not null);
    }
}
