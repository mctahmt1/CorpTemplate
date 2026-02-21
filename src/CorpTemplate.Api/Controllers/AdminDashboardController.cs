using CorpTemplate.Api.Authorization;
using CorpTemplate.Application.Common.Responses;
using CorpTemplate.Application.Dashboard.DTOs;
using CorpTemplate.Application.Dashboard.Queries.GetDashboardSummary;
using CorpTemplate.Domain.Interfaces.Localization;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CorpTemplate.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/admin/dashboard")]
public sealed class AdminDashboardController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILocalizationService _localizationService;

    public AdminDashboardController(IMediator mediator, ILocalizationService localizationService)
    {
        _mediator = mediator;
        _localizationService = localizationService;
    }

    [HttpGet("summary")]
    [Authorize(Policy = Policies.UsersRead)]
    [ProducesResponseType(typeof(ApiResponse<DashboardSummaryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSummary([FromQuery] GetDashboardSummaryQuery query, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(ApiResponse<DashboardSummaryDto>.SuccessResponse(result, _localizationService.GetString("Dashboard.Retrieved")));
    }
}

