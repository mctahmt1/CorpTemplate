using CorpTemplate.Api.Authorization;
using CorpTemplate.Application.Common.Responses;
using CorpTemplate.Application.Settings.Localization.Commands.UpdateLocalizationSettings;
using CorpTemplate.Application.Settings.Localization.DTOs;
using CorpTemplate.Application.Settings.Localization.Queries.GetLocalizationSettings;
using CorpTemplate.Domain.Interfaces.Localization;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CorpTemplate.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/admin/settings/localization")]
public sealed class AdminLocalizationSettingsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILocalizationService _localizationService;

    public AdminLocalizationSettingsController(IMediator mediator, ILocalizationService localizationService)
    {
        _mediator = mediator;
        _localizationService = localizationService;
    }

    [HttpGet]
    [Authorize(Policy = Policies.UsersRead)]
    [ProducesResponseType(typeof(ApiResponse<LocalizationSettingsDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get([FromQuery] GetLocalizationSettingsQuery query, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(ApiResponse<LocalizationSettingsDto>.SuccessResponse(
            result,
            _localizationService.GetString("Settings.Localization.Retrieved")));
    }

    [HttpPut]
    [Authorize(Policy = Policies.SettingsUpdate)]
    [ProducesResponseType(typeof(ApiResponse<LocalizationSettingsUpdateResultDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(
        [FromBody] UpdateLocalizationSettingsCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(ApiResponse<LocalizationSettingsUpdateResultDto>.SuccessResponse(
            result,
            _localizationService.GetString("Settings.Localization.Updated")));
    }
}
