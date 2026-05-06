using AuthService.Application.DTOs;
using MediatR;

namespace AuthService.Application.Queries;

public record GetUserProfileQuery(Guid UserId) : IRequest<UserProfileDto>;
