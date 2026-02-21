using CorpTemplate.Application.Dashboard.DTOs;
using CorpTemplate.Domain.Interfaces.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CorpTemplate.Application.Dashboard.Queries.GetDashboardSummary;

public sealed class GetDashboardSummaryQueryHandler : IRequestHandler<GetDashboardSummaryQuery, DashboardSummaryDto>
{
    private readonly IUserRepository _userRepository;
    private readonly IRequestAnalyticsRepository _requestAnalyticsRepository;

    public GetDashboardSummaryQueryHandler(IUserRepository userRepository, IRequestAnalyticsRepository requestAnalyticsRepository)
    {
        _userRepository = userRepository;
        _requestAnalyticsRepository = requestAnalyticsRepository;
    }

    public async Task<DashboardSummaryDto> Handle(GetDashboardSummaryQuery request, CancellationToken cancellationToken)
    {
        var days = request.Days < 1 ? 7 : request.Days;
        var today = DateTime.UtcNow.Date;
        var fromDate = today.AddDays(-(days - 1));

        var totalUsers = await _userRepository.Query().CountAsync(cancellationToken);
        var activeUsers = await _userRepository.Query().CountAsync(x => x.IsActive, cancellationToken);
        var trafficSnapshot = await _requestAnalyticsRepository.GetTrafficSnapshotAsync(fromDate, today, cancellationToken);

        return new DashboardSummaryDto
        {
            TotalUsers = totalUsers,
            ActiveUsers = activeUsers,
            ApiRequestsToday = trafficSnapshot.ApiRequestsToday,
            FailedRequestsToday = trafficSnapshot.FailedRequestsToday,
            WebRequestsToday = trafficSnapshot.WebRequestsToday,
            WebUniqueVisitorsToday = trafficSnapshot.WebUniqueVisitorsToday,
            DailyPoints = trafficSnapshot.DailyPoints
                .Select(x => new DashboardDailyPointDto(
                    x.DateUtc,
                    x.TotalRequests,
                    x.FailedRequests,
                    x.WebRequests,
                    x.WebUniqueVisitors))
                .ToArray()
        };
    }
}

