using backend.Models;

namespace backend.Services;

public enum ChangeResult
{
    Ok,
    NotFound,
    Conflict,
    Forbidden,
    InvalidAssignee
}

public interface IRequestService
{
    string Describe();

    ServiceRequest Create(
        string title,
        int categoryId,
        string description,
        int createdByUserId
    );

    List<ServiceRequest> GetAll();

    ServiceRequest? GetById(int id);

    (ChangeResult Result, ServiceRequest? Item) Assign(
        int id,
        int assigneeUserId
    );

    (ChangeResult Result, ServiceRequest? Item) ChangeStatus(
        int id,
        string status,
        int executorUserId
    );
}