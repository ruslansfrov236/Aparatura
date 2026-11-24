

namespace aparatura.entity.Entity.Identity;

public sealed class AppUser:IdentityUser<string>
{
    public string  FirstName { get; set; } = null!;
    public string LastName { get; set; }= null!;

    public string RefreshToken { get; set; } = null;
    public DateTime RefreshExpiredAt { get; set; }

    public List<MessageView> MessageViews { get; set; } = new List<MessageView>();
}