using Techsyslog.Domain.Exceptions;

namespace Techsyslog.Domain.Entities;
public sealed class User
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public DateTime CreatedAtUtc { get; private set; }
    private User() { }
    public static User Create(Guid id, string name, string email, string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Name is required.");

        if (string.IsNullOrWhiteSpace(email))
            throw new DomainException("Email is required.");

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainException("Password hash is required.");

        return new User
        {
            Id = id,
            Name = name.Trim(),
            Email = email.Trim().ToLowerInvariant(),
            PasswordHash = passwordHash,
            CreatedAtUtc = DateTime.UtcNow
        };
    }
    public static User FromPersistence(
        Guid id,
        string name,
        string email,
        string passwordHash,
        DateTime createdAtUtc) =>
        new()
        {
            Id = id,
            Name = name,
            Email = email,
            PasswordHash = passwordHash,
            CreatedAtUtc = createdAtUtc
        };
}