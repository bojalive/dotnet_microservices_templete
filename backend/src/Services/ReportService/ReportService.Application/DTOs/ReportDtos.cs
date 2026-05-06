namespace ReportService.Application.DTOs;

public record ReportDto(
    Guid Id,
    string Type,
    string Status,
    string RequestedBy,
    string? Data,
    string? ErrorMessage,
    DateTime? CompletedAt,
    DateTime CreatedAt
);

public record PagedReports(IEnumerable<ReportDto> Items, int TotalCount, int Page, int PageSize);

public record DashboardStatsDto(
    int TotalUsers,
    int TotalNotifications,
    int TotalReports,
    int ActiveUsers,
    IEnumerable<DailyStatDto> UserRegistrationsByDay,
    IEnumerable<DailyStatDto> NotificationsByDay,
    IEnumerable<TypeStatDto> NotificationsByType
);

public record DailyStatDto(string Date, int Count);
public record TypeStatDto(string Type, int Count);
