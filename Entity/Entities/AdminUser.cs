namespace Entity.Entities;

public class AdminUser
{
    public int AdminUserId { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
}
