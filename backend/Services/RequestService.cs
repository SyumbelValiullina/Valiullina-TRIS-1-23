using backend.Data;
using backend.Models;

namespace backend.Services;

public class RequestService : IRequestService
{
    private readonly AppDbContext _db;

    public RequestService(AppDbContext db)
    {
        _db = db;
    }

    public string Describe() =>
        "RequestService: EF Core PostgreSQL (lab 11)";

    public ServiceRequest Create(
        string title,
        int categoryId,
        string description,
        int createdByUserId)
    {
        var maxId = _db.ServiceRequests.Any()
            ? _db.ServiceRequests.Max(x => x.Id)
            : 0;

        var nextId = maxId + 1;

        var item = new ServiceRequest
        {
            Number = $"ЗЯВ-{nextId:D4}",
            Title = title,
            Description = description,
            CategoryId = categoryId,
            Status = RequestStatus.New,
            CreatedByUserId = createdByUserId
        };

        _db.ServiceRequests.Add(item);
        _db.SaveChanges();

        return item;
    }

    public List<ServiceRequest> GetAll()
    {
        return _db.ServiceRequests.ToList();
    }

    public ServiceRequest? GetById(int id)
    {
        return _db.ServiceRequests
            .FirstOrDefault(x => x.Id == id);
    }

    public (ChangeResult Result, ServiceRequest? Item) Assign(
        int id,
        int assigneeUserId)
    {
        var item = _db.ServiceRequests
            .FirstOrDefault(x => x.Id == id);

        if (item == null)
            return (ChangeResult.NotFound, null);

        if (item.Status != RequestStatus.New)
            return (ChangeResult.Conflict, null);

        var executor = _db.Users
            .FirstOrDefault(u => u.Id == assigneeUserId);

        if (executor == null || executor.Role != UserRoles.Executor)
            return (ChangeResult.InvalidAssignee, null);

        item.AssigneeUserId = assigneeUserId;

        _db.SaveChanges();

        return (ChangeResult.Ok, item);
    }

    public (ChangeResult Result, ServiceRequest? Item) ChangeStatus(
        int id,
        string status,
        int executorUserId)
    {
        var item = _db.ServiceRequests
            .FirstOrDefault(x => x.Id == id);

        if (item == null)
            return (ChangeResult.NotFound, null);

        if (item.AssigneeUserId != executorUserId)
            return (ChangeResult.Forbidden, null);

        bool allowedTransition =
            (item.Status == RequestStatus.New &&
             status == RequestStatus.InProgress)
            ||
            (item.Status == RequestStatus.InProgress &&
             (status == RequestStatus.Closed ||
              status == RequestStatus.Cancelled));

        if (!allowedTransition)
            return (ChangeResult.Conflict, null);

        item.Status = status;

        _db.SaveChanges();

        return (ChangeResult.Ok, item);
    }
}