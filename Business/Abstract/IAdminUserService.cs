using Entity.Entities;

namespace Business.Abstract;

public interface IAdminUserService
{
    /// <summary>Returns the user when the e-mail and password match, otherwise null.</summary>
    AdminUser? TLogin(string email, string password);

    bool TAnyAdmin();
    void TCreateAdmin(string email, string password);
}
