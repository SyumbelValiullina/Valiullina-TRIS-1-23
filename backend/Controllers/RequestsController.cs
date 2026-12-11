using System.Security.Claims;
using backend.Dtos;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Authorize]
[Route("api/requests")]
public class RequestsController : ControllerBase
{
    private readonly IRequestService _service;
    private readonly ILogger<RequestsController> _logger;

    public RequestsController(
        IRequestService service,
        ILogger<RequestsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    private int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private string CurrentRole =>
        User.FindFirstValue(ClaimTypes.Role)!;

    [HttpGet]
    public IActionResult GetAll()
    {
        var all = _service.GetAll();

        IEnumerable<ServiceRequest> visible = CurrentRole switch
        {
            UserRoles.Customer =>
                all.Where(x => x.CreatedByUserId == CurrentUserId),

            UserRoles.Executor =>
                all.Where(x => x.AssigneeUserId == CurrentUserId),

            UserRoles.Manager => all,

            _ => Enumerable.Empty<ServiceRequest>()
        };

        return Ok(visible.Select(RequestResponse.From).ToList());
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var item = _service.GetById(id);

        if (item == null)
            return Problem(title: "Request not found", statusCode: 404);

        bool canView = CurrentRole switch
        {
            UserRoles.Customer =>
                item.CreatedByUserId == CurrentUserId,

            UserRoles.Executor =>
                item.AssigneeUserId == CurrentUserId,

            UserRoles.Manager => true,

            _ => false
        };

        if (!canView)
            return Forbid();

        return Ok(RequestResponse.From(item));
    }

    [Authorize(Roles = UserRoles.Customer)]
    [HttpPost]
    public IActionResult Create(CreateRequestDto dto)
    {
        var title = (dto.Title ?? "").Trim();
        var description = (dto.Description ?? "").Trim();

        if (title.Length < 5 || title.Length > 80)
            return Problem(
                title: "Validation failed",
                detail: "title must be 5-80 characters",
                statusCode: 400
            );

        if (dto.CategoryId is null || dto.CategoryId <= 0)
            return Problem(
                title: "Validation failed",
                detail: "categoryId must be greater than 0",
                statusCode: 400
            );

        if (description.Length < 10 || description.Length > 500)
            return Problem(
                title: "Validation failed",
                detail: "description must be 10-500 characters",
                statusCode: 400
            );

        try
        {
            var created = _service.Create(
                title,
                dto.CategoryId.Value,
                description,
                CurrentUserId
            );

            return CreatedAtAction(
                nameof(GetById),
                new { id = created.Id },
                RequestResponse.From(created)
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(
                "CreateRequest failed: {Error}",
                ex.GetType().Name
            );

            return Problem(
                title: "Internal server error",
                statusCode: 500
            );
        }
    }

    [Authorize(Roles = UserRoles.Manager)]
    [HttpPatch("{id:int}/assignee")]
    public IActionResult Assign(int id, AssigneeDto dto)
    {
        if (dto.AssigneeUserId is null || dto.AssigneeUserId <= 0)
            return Problem(
                title: "Validation failed",
                statusCode: 400
            );

        var (result, item) = _service.Assign(
            id,
            dto.AssigneeUserId.Value
        );

        return ToResponse(result, item);
    }

    [Authorize(Roles = UserRoles.Executor)]
    [HttpPatch("{id:int}/status")]
    public IActionResult ChangeStatus(int id, StatusDto dto)
    {
        if (dto.Status is null || !RequestStatus.All.Contains(dto.Status))
            return Problem(
                title: "Validation failed",
                detail: "status must be New, InProgress, Closed or Cancelled",
                statusCode: 400
            );

        var (result, item) = _service.ChangeStatus(
            id,
            dto.Status,
            CurrentUserId
        );

        return ToResponse(result, item);
    }

    private IActionResult ToResponse(
        ChangeResult result,
        ServiceRequest? item)
    {
        return result switch
        {
            ChangeResult.NotFound =>
                Problem(title: "Request not found", statusCode: 404),

            ChangeResult.Forbidden =>
                Forbid(),

            ChangeResult.InvalidAssignee =>
                Problem(
                    title: "Invalid assignee",
                    detail: "The selected user must have the Executor role.",
                    statusCode: 400
                ),

            ChangeResult.Conflict =>
                Problem(
                    title: "Conflict with request state",
                    statusCode: 409
                ),

            _ => Ok(RequestResponse.From(item!))
        };
    }
}