namespace AuthService.Domain.Exceptions;

public class DomainException(string message) : Exception(message);

public class UserNotFoundException(Guid userId)
    : DomainException($"User with ID '{userId}' was not found.");

public class UserAlreadyExistsException(string email)
    : DomainException($"A user with email '{email}' already exists.");

public class InvalidCredentialsException()
    : DomainException("Invalid email or password.");

public class AccountDeactivatedException()
    : DomainException("This account has been deactivated.");
