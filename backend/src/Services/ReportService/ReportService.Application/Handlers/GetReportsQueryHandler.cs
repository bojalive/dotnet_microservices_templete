using MediatR;
using ReportService.Application.DTOs;
using ReportService.Application.Queries;
using ReportService.Domain.Entities;
using ReportService.Domain.Repositories;

namespace ReportService.Application.Handlers;

public class GetReportsQueryHandler(IReportRepository repository)
    : IRequestHandler<GetReportsQuery, PagedReports>
{
    public async Task<PagedReports> Handle(GetReportsQuery request, CancellationToken ct)
    {
        var (items, total) = await repository.GetAllAsync(request.Page, request.PageSize, request.Type, ct);
        var dtos = items.Select(MapToDto);
        return new PagedReports(dtos, total, request.Page, request.PageSize);
    }

    private static ReportDto MapToDto(Report r) =>
        new(r.Id, r.Type.ToString(), r.Status.ToString(), r.RequestedBy, r.Data, r.ErrorMessage, r.CompletedAt, r.CreatedAt);
}

public class GetReportByIdQueryHandler(IReportRepository repository)
    : IRequestHandler<GetReportByIdQuery, ReportDto?>
{
    public async Task<ReportDto?> Handle(GetReportByIdQuery request, CancellationToken ct)
    {
        var r = await repository.GetByIdAsync(request.ReportId, ct);
        if (r is null) return null;
        return new ReportDto(r.Id, r.Type.ToString(), r.Status.ToString(), r.RequestedBy, r.Data, r.ErrorMessage, r.CompletedAt, r.CreatedAt);
    }
}
