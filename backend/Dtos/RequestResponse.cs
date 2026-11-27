using backend.Models;

namespace backend.Dtos;

public record RequestResponse(
    int Id,
    string Number,
    string Title,
    string Description,
    int CategoryId,
    string Status,
    int? AssigneeUserId)
{
    public static RequestResponse From(ServiceRequest r) =>
        new(r.Id, r.Number, r.Title, r.Description, r.CategoryId, r.Status, r.AssigneeUserId);
}