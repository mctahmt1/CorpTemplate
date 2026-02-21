using FluentValidation;

namespace CorpTemplate.Application.Dashboard.Queries.GetDashboardSummary;

public sealed class GetDashboardSummaryQueryValidator : AbstractValidator<GetDashboardSummaryQuery>
{
    public GetDashboardSummaryQueryValidator()
    {
        RuleFor(x => x.Days)
            .InclusiveBetween(1, 30);
    }
}

