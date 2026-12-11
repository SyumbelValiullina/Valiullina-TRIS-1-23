namespace backend.Models;

public class ServiceRequest
{
    public int Id { get; set; }
    public string Number { get; set; } = "";
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public int CategoryId { get; set; }
    public string Status { get; set; } = RequestStatus.New;
    public int? AssigneeUserId { get; set; }
    public int? CreatedByUserId { get; set; }
}