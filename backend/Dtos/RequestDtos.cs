namespace backend.Dtos;

public record CreateRequestDto(string? Title, int? CategoryId, string? Description);

public record AssigneeDto(int? AssigneeUserId);

public record StatusDto(string? Status);