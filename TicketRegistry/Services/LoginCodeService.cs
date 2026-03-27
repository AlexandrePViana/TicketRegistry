using TicketRegistry.Data;
using TicketRegistry.Domain;
using Microsoft.EntityFrameworkCore;

namespace TicketRegistry.Services;

public class LoginCodeService
{
    private readonly AppDbContext _db;

    public LoginCodeService(AppDbContext db)
    {
        _db = db;
    }

    public Task<UserLoginCode?> ValidateCodeAsync(string code)
        => _db.UserLoginCodes
            .FirstOrDefaultAsync(u => u.Code == code && u.IsActive);

    public async Task<UserLoginCode> CreateCodeAsync(string code, string displayName, UserRole role = UserRole.Staff)
    {
        var user = new UserLoginCode
        {
            Code = code,
            DisplayName = displayName,
            Role = role,
            IsActive = true
        };

        _db.UserLoginCodes.Add(user);
        await _db.SaveChangesAsync();
        return user;
    }
}
