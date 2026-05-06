using AuthService.Domain.Events;
using Shared.Domain;

namespace AuthService.Domain.Entities;

public class User : AggregateRoot
{
    public string Email { get; private set; } = string.Empty;
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public bool IsActive { get; private set; } = true;
    public string Role { get; private set; } = "User";
    public DateTime? LastLoginAt { get; private set; }

    private User() { }

    public static User Create(string email, string firstName, string lastName, string passwordHash, string role = "User")
    {
        var user = new User
        {
            Email = email.ToLowerInvariant(),
            FirstName = firstName,
            LastName = lastName,
            PasswordHash = passwordHash,
            Role = role
        };

        user.RaiseDomainEvent(new UserRegisteredDomainEvent(user.Id, user.Email, user.FirstName, user.LastName));
        user.IncrementVersion();
        return user;
    }

    public void RecordLogin()
    {
        LastLoginAt = DateTime.UtcNow;
        RaiseDomainEvent(new UserLoggedInDomainEvent(Id, Email));
        IncrementVersion();
        SetUpdatedAt();
    }

    public void ChangePassword(string newPasswordHash)
    {
        PasswordHash = newPasswordHash;
        IncrementVersion();
        SetUpdatedAt();
    }

    public void Deactivate()
    {
        IsActive = false;
        IncrementVersion();
        SetUpdatedAt();
    }

    public void PromoteToAdmin()
    {
        Role = "Admin";
        IncrementVersion();
        SetUpdatedAt();
    }
}
