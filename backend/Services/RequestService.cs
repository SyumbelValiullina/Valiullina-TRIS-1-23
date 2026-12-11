using backend.Data;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public class RequestService : IRequestService
{
    private readonly AppDbContext _db;

    public RequestService(AppDbContext db)
    {
        _db = db;
    }

    public string Describe() => "RequestService: EF Core PostgreSQL (lab 10)";

    public ServiceRequest Create(string title, int categoryId, string description)
    {
        // Находим максимальный Id, чтобы сгенерировать следующий номер ЗЯВ-XXXX
        var maxId = _db.ServiceRequests.Any() ? _db.ServiceRequests.Max(x => x.Id) : 0;
        var nextId = maxId + 1;

        var item = new ServiceRequest
        {
            Number = $"ЗЯВ-{nextId:D4}",
            Title = title,
            Description = description,
            CategoryId = categoryId,
            Status = RequestStatus.New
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
        return _db.ServiceRequests.FirstOrDefault(x => x.Id == id);
    }

    public (ChangeResult Result, ServiceRequest? Item) Assign(int id, int assigneeUserId)
    {
        var item = _db.ServiceRequests.FirstOrDefault(x => x.Id == id);
        if (item is null) return (ChangeResult.NotFound, null);

        if (item.Status is RequestStatus.Closed or RequestStatus.Cancelled)
            return (ChangeResult.Conflict, null);

        item.AssigneeUserId = assigneeUserId;
        _db.SaveChanges();
        return (ChangeResult.Ok, item);
    }

    public (ChangeResult Result, ServiceRequest? Item) ChangeStatus(int id, string status)
    {
        var item = _db.ServiceRequests.FirstOrDefault(x => x.Id == id);
        if (item is null) return (ChangeResult.NotFound, null);

        if (item.Status is RequestStatus.Closed or RequestStatus.Cancelled)
            return (ChangeResult.Conflict, null);

        if (status == RequestStatus.InProgress && item.AssigneeUserId is null)
            return (ChangeResult.Conflict, null);

        item.Status = status;
        _db.SaveChanges();
        return (ChangeResult.Ok, item);
    }
}