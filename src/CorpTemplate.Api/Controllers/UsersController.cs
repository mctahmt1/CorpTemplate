using CorpTemplate.Api.Authorization;
using CorpTemplate.Application.Common.Responses;
using CorpTemplate.Application.Users.Commands.CreateUser;
using CorpTemplate.Application.Users.Commands.DeleteUser;
using CorpTemplate.Application.Users.Commands.UpdateUser;
using CorpTemplate.Application.Users.DTOs;
using CorpTemplate.Application.Users.Queries.GetUserById;
using CorpTemplate.Application.Users.Queries.GetUsersPaged;
using CorpTemplate.Domain.Interfaces.Localization;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CorpTemplate.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/users")]
public sealed class UsersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILocalizationService _localizationService;

    public UsersController(IMediator mediator, ILocalizationService localizationService)
    {
        _mediator = mediator;
        _localizationService = localizationService;
    }

    [HttpPost]
    [Authorize(Policy = Policies.UsersCreate)]
    [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create([FromBody] CreateUserCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(ApiResponse<UserDto>.SuccessResponse(result, _localizationService.GetString("Users.Created")));
    }

    [HttpGet("{id:guid}")]
    [Authorize(Policy = Policies.UsersRead)]
    [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById([FromRoute] GetUserByIdQuery query, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(ApiResponse<UserDto>.SuccessResponse(result, _localizationService.GetString("Users.Retrieved")));
    }

    [HttpGet]
    [Authorize(Policy = Policies.UsersRead)]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<UserDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPaged([FromQuery] GetUsersPagedQuery query, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(ApiResponse<PagedResult<UserDto>>.SuccessResponse(result, _localizationService.GetString("Users.Listed")));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = Policies.UsersUpdate)]
    [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateUserCommand command, CancellationToken cancellationToken)
    {
        if (id != command.Id)
        {
            var message = _localizationService.GetString("Common.ValidationError");
            var errors = new[] { new ApiError("RouteIdMismatch", message) };
            return BadRequest(ApiResponse<object?>.ErrorResponse(message, errors, HttpContext.TraceIdentifier));
        }

        var result = await _mediator.Send(command, cancellationToken);

        return Ok(ApiResponse<UserDto>.SuccessResponse(result, _localizationService.GetString("Users.Updated")));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = Policies.UsersDelete)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete([FromRoute] DeleteUserCommand command, CancellationToken cancellationToken)
    {
        await _mediator.Send(command, cancellationToken);
        return Ok(ApiResponse<object?>.SuccessResponse(null, _localizationService.GetString("Users.Deleted")));
    }
}
