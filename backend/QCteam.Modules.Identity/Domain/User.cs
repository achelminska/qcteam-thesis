using Microsoft.AspNetCore.Identity;
using QCteam.SharedKernel;

namespace QCteam.Modules.Identity.Domain;

// Id, Email, PasswordHash i pola blokady konta (LockoutEnd, AccessFailedCount) pochodzą z IdentityUser.
// Własne są imię, nazwisko, rola oraz pola wspólne dla wszystkich tabel (te same co w BaseEntity; User nie może po niej dziedziczyć,
// bo dziedziczy już po IdentityUser).
public class User : IdentityUser<Guid>
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public UserRole Role { get; set; } = UserRole.Controller;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }
}
