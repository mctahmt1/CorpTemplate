using CorpTemplate.Application.Common.Responses;
using CorpTemplate.Application.Profile.Commands.ChangeMyPassword;
using CorpTemplate.Application.Profile.Commands.UpdateMyProfile;
using CorpTemplate.Application.Profile.DTOs;
using CorpTemplate.Application.Profile.Queries.GetMyProfile;
using CorpTemplate.Domain.Interfaces.Localization;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CorpTemplate.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/profile")]
public sealed class ProfileController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILocalizationService _localizationService;

    public ProfileController(IMediator mediator, ILocalizationService localizationService)
    {
        _mediator = mediator;
        _localizationService = localizationService;
    }

    [HttpGet("me")]
    [ProducesResponseType(typeof(ApiResponse<MyProfileDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMe([FromQuery] GetMyProfileQuery query, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(ApiResponse<MyProfileDto>.SuccessResponse(result, _localizationService.GetString("Profile.Retrieved")));
    }

    [HttpPut("me")]
    [ProducesResponseType(typeof(ApiResponse<MyProfileDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateMe([FromBody] UpdateMyProfileCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(ApiResponse<MyProfileDto>.SuccessResponse(result, _localizationService.GetString("Profile.Updated")));
    }

    [HttpPut("me/password")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ChangePassword([FromBody] ChangeMyPasswordCommand command, CancellationToken cancellationToken)
    {
        await _mediator.Send(command, cancellationToken);
        return Ok(ApiResponse<object?>.SuccessResponse(null, _localizationService.GetString("Profile.PasswordUpdated")));
    }
}
