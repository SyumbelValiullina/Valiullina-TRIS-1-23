using backend.Dtos;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/requests")]
public class RequestsController : ControllerBase
{
    private readonly IRequestService _service;
    private readonly ILogger<RequestsController> _logger;

    public RequestsController(IRequestService service, ILogger<RequestsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult GetAll() =>
        Ok(_service.GetAll().Select(RequestResponse.From).ToList());

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var item = _service.GetById(id);
        if (item is null) return Problem(title: "Request not found", statusCode: 404);
        return Ok(RequestResponse.From(item));
    }

    [HttpPost]
    public IActionResult Create(CreateRequestDto dto)
    {
        var title = (dto.Title ?? "").Trim();
        var description = (dto.Description ?? "").Trim();

        if (title.Length < 5 || title.Length > 80)
            return Problem(title: "Validation failed", detail: "title must be 5-80 characters", statusCode: 400);
        if (dto.CategoryId is null || dto.CategoryId <= 0)
            return Problem(title: "Validation failed", detail: "categoryId must be an integer greater than 0", statusCode: 400);
        if (description.Length < 10 || description.Length > 500)
            return Problem(title: "Validation failed", detail: "description must be 10-500 characters", statusCode: 400);

        try
        {
            // throw new InvalidOperationException("test"); // для проверки лога
            var created = _service.Create(title, dto.CategoryId.Value, description);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, RequestResponse.From(created));
        }
        catch (Exception ex)
        {
            _logger.LogError("CreateRequest failed; categoryId={CategoryId}; error={Error}",
                dto.CategoryId, ex.GetType().Name);
            return Problem(title: "Internal server error", statusCode: 500);
        }
    }

    [HttpPatch("{id:int}/assignee")]
    public IActionResult Assign(int id, AssigneeDto dto)
    {
        if (dto.AssigneeUserId is null || dto.AssigneeUserId <= 0)
            return Problem(title: "Validation failed", detail: "assigneeUserId must be an integer greater than 0", statusCode: 400);

        var (result, item) = _service.Assign(id, dto.AssigneeUserId.Value);
        return ToResponse(result, item);
    }

    [HttpPatch("{id:int}/status")]
    public IActionResult ChangeStatus(int id, StatusDto dto)
    {
        if (dto.Status is null || !RequestStatus.All.Contains(dto.Status))
            return Problem(title: "Validation failed",
                detail: "status must be one of: New, InProgress, Closed, Cancelled", statusCode: 400);

        var (result, item) = _service.ChangeStatus(id, dto.Status);
        return ToResponse(result, item);
    }

    private IActionResult ToResponse(ChangeResult result, ServiceRequest? item) => result switch
    {
        ChangeResult.NotFound => Problem(title: "Request not found", statusCode: 404),
        ChangeResult.Conflict => Problem(title: "Conflict with request state",
            detail: "closed or cancelled requests cannot change; InProgress requires an assignee",
            statusCode: 409),
        _ => Ok(RequestResponse.From(item!))
    };
}