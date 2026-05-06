using MediatR;
using ReportService.Application.DTOs;
using ReportService.Domain.Entities;

namespace ReportService.Application.Queries;

public record GetReportsQuery(int Page = 1, int PageSize = 20, ReportType? Type = null) : IRequest<PagedReports>;

public record GetReportByIdQuery(Guid ReportId) : IRequest<ReportDto?>;

public record GetDashboardStatsQuery(int DaysBack = 30) : IRequest<DashboardStatsDto>;
