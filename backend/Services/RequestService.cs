using backend.Models;

namespace backend.Services;

public class RequestService : IRequestService
{
    private readonly List<ServiceRequest> _items = new();
    private readonly object _lock = new();
    private int _nextId = 1;

    public string Describe() => "RequestService: in-memory storage (lab 08)";

    public ServiceRequest Create(string title, int categoryId, string description)
    {
        lock (_lock)
        {
            var id = _nextId++;
            var item = new ServiceRequest
            {
                Id = id,
                Number = $"ЗЯВ-{id:D4}",
                Title = title,
                Description = description,
                CategoryId = categoryId,
                Status = RequestStatus.New
            };
            _items.Add(item);
            return item;
        }
    }

    public List<ServiceRequest> GetAll()
    {
        lock (_lock) { return _items.ToList(); }
    }

    public ServiceRequest? GetById(int id)
    {
        lock (_lock) { return _items.FirstOrDefault(x => x.Id == id); }
    }

    public (ChangeResult Result, ServiceRequest? Item) Assign(int id, int assigneeUserId)
    {
        lock (_lock)
        {
            var item = _items.FirstOrDefault(x => x.Id == id);
            if (item is null) return (ChangeResult.NotFound, null);

            if (item.Status is RequestStatus.Closed or RequestStatus.Cancelled)
                return (ChangeResult.Conflict, null);

            item.AssigneeUserId = assigneeUserId;
            return (ChangeResult.Ok, item);
        }
    }

    public (ChangeResult Result, ServiceRequest? Item) ChangeStatus(int id, string status)
    {
        lock (_lock)
        {
            var item = _items.FirstOrDefault(x => x.Id == id);
            if (item is null) return (ChangeResult.NotFound, null);

            if (item.Status is RequestStatus.Closed or RequestStatus.Cancelled)
                return (ChangeResult.Conflict, null);

            if (status == RequestStatus.InProgress && item.AssigneeUserId is null)
                return (ChangeResult.Conflict, null);

            item.Status = status;
            return (ChangeResult.Ok, item);
        }
    }
}