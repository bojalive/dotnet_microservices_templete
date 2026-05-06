using FluentValidation;
using MediatR;
using ReportService.Application.DTOs;
using ReportService.Domain.Entities;

namespace ReportService.Application.Commands;

public record GenerateReportCommand(ReportType Type, string RequestedBy) : IRequest<ReportDto>;

public class GenerateReportCommandValidator : AbstractValidator<GenerateReportCommand>
{
    public GenerateReportCommandValidator()
    {
        RuleFor(x => x.RequestedBy).NotEmpty().MaximumLength(255);
    }
}
