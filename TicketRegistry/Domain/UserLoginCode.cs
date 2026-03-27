namespace TicketRegistry.Domain;

public enum UserRole
{
    Staff = 0,
    Admin = 1
}

public class UserLoginCode
{
    public int Id { get; set; }
    public string Code { get; set; } = default!;
    public string DisplayName { get; set; } = default!;
    public bool IsActive { get; set; } = true;
    public UserRole Role { get; set; } = UserRole.Staff;
}
