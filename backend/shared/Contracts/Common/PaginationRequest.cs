using FluentValidation;

namespace ProjectEclipse.Contracts.Common;

/// <summary>A standard request for a page of data.</summary>
public sealed record PaginationRequest
{
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}

/// <summary>Validates <see cref="PaginationRequest"/> bounds.</summary>
public sealed class PaginationRequestValidator : AbstractValidator<PaginationRequest>
{
    public const int MaxPageSize = 100;

    public PaginationRequestValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, MaxPageSize);
    }
}
