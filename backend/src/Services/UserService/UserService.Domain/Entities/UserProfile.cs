using Shared.Domain;

namespace UserService.Domain.Entities;

public class UserProfile : AggregateRoot
{
    public string Email { get; private set; } = string.Empty;
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string? AvatarUrl { get; private set; }
    public string? PhoneNumber { get; private set; }
    public string? Bio { get; private set; }
    public bool IsActive { get; private set; } = true;

    private UserProfile() { }

    public static UserProfile Create(Guid authUserId, string email, string firstName, string lastName)
    {
        var profile = new UserProfile
        {
            Id = authUserId,  // Mirrors the auth user ID for cross-service correlation
            Email = email,
            FirstName = firstName,
            LastName = lastName
        };
        profile.IncrementVersion();
        return profile;
    }

    public void Update(string firstName, string lastName, string? phone, string? bio, string? avatarUrl)
    {
        FirstName = firstName;
        LastName = lastName;
        PhoneNumber = phone;
        Bio = bio;
        AvatarUrl = avatarUrl;
        IncrementVersion();
        SetUpdatedAt();
    }

    public void Deactivate()
    {
        IsActive = false;
        IncrementVersion();
        SetUpdatedAt();
    }
}
