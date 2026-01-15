namespace Entities;

public enum UserRole
{
    Admin,
    Manager,
    User
}
public class User
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public string Email { get; set; } =string.Empty;
    public string Password { get; set; } = string.Empty;
}
