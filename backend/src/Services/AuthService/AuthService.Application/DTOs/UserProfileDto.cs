namespace AuthService.Application.DTOs;

public record UserProfileDto(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    string Role,
    DateTime? LastLoginAt,
    DateTime CreatedAt
);
