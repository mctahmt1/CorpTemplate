using CorpTemplate.Api.Authorization;
using CorpTemplate.Application.AdminUsers.Commands.CreateAdminUser;
using CorpTemplate.Application.AdminUsers.Commands.DeleteAdminUser;
using CorpTemplate.Application.AdminUsers.Commands.UpdateAdminUser;
using CorpTemplate.Application.AdminUsers.DTOs;
using CorpTemplate.Application.AdminUsers.Queries.GetAdminUserById;
using CorpTemplate.Application.AdminUsers.Queries.GetAdminUsersPaged;
using CorpTemplate.Application.Common.Responses;
using CorpTemplate.Domain.Interfaces.Localization;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CorpTemplate.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/admin/users")]
public sealed class AdminUsersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILocalizationService _localizationService;

    public AdminUsersController(IMediator mediator, ILocalizationService localizationService)
    {
        _mediator = mediator;
        _localizationService = localizationService;
    }

    [HttpGet]
    [Authorize(Policy = Policies.UsersRead)]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<AdminUserDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPaged([FromQuery] GetAdminUsersPagedQuery query, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(ApiResponse<PagedResult<AdminUserDto>>.SuccessResponse(result, _localizationService.GetString("Users.Listed")));
    }

    [HttpGet("{id:guid}")]
    [Authorize(Policy = Policies.UsersRead)]
    [ProducesResponseType(typeof(ApiResponse<AdminUserDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetAdminUserByIdQuery(id), cancellationToken);
        return Ok(ApiResponse<AdminUserDto>.SuccessResponse(result, _localizationService.GetString("Users.Retrieved")));
    }

    [HttpPost]
    [Authorize(Policy = Policies.UsersCreate)]
    [ProducesResponseType(typeof(ApiResponse<AdminUserDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create([FromBody] CreateAdminUserCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(ApiResponse<AdminUserDto>.SuccessResponse(result, _localizationService.GetString("Users.Created")));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = Policies.UsersUpdate)]
    [ProducesResponseType(typeof(ApiResponse<AdminUserDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateAdminUserCommand command, CancellationToken cancellationToken)
    {
        if (id != command.Id)
        {
            var message = _localizationService.GetString("Common.ValidationError");
            var errors = new[] { new ApiError("RouteIdMismatch", message) };
            return BadRequest(ApiResponse<object?>.ErrorResponse(message, errors, HttpContext.TraceIdentifier));
        }

        var result = await _mediator.Send(command, cancellationToken);
        return Ok(ApiResponse<AdminUserDto>.SuccessResponse(result, _localizationService.GetString("Users.Updated")));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = Policies.UsersDelete)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new DeleteAdminUserCommand(id), cancellationToken);
        return Ok(ApiResponse<object?>.SuccessResponse(null, _localizationService.GetString("Users.Deleted")));
    }
}
