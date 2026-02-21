using CorpTemplate.Application.Common.Messaging;
using CorpTemplate.Application.Dashboard.DTOs;

namespace CorpTemplate.Application.Dashboard.Queries.GetDashboardSummary;

public sealed class GetDashboardSummaryQuery : IQuery<DashboardSummaryDto>
{
    public int Days { get; init; } = 7;
}

