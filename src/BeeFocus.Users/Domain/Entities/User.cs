using BeeFocus.Shared.Kernel;

namespace BeeFocus.Users.Domain.Entities;

public class User : BaseEntity
{
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public string? FullName { get; set; }
}