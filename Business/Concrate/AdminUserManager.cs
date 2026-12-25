using Business.Abstract;
using DataAccess.Abstract;
using Entity.Entities;
using Microsoft.AspNetCore.Identity;

namespace Business.Concrate;

public class AdminUserManager(IRepository<AdminUser> _repository, IPasswordHasher<AdminUser> _hasher) : IAdminUserService
{
    private const int MinimumPasswordLength = 10;

    public AdminUser? TLogin(string email, string password)
    {
        var normalizedEmail = Normalize(email);
        var user = _repository.GetByFilter(x => x.Email == normalizedEmail);
        if (user is null)
        {
            // Do the same work for unknown addresses, so response time does not reveal which ones exist.
            _hasher.HashPassword(new AdminUser(), password);
            return null;
        }

        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, password);
        return result == PasswordVerificationResult.Failed ? null : user;
    }

    public bool TAnyAdmin()
    {
        return _repository.Count() > 0;
    }

    public void TCreateAdmin(string email, string password)
    {
        if (password.Length < MinimumPasswordLength)
            throw new ArgumentException($"The admin password must be at least {MinimumPasswordLength} characters long.");

        var user = new AdminUser { Email = Normalize(email) };
        user.PasswordHash = _hasher.HashPassword(user, password);
        _repository.Crate(user);
    }

    private static string Normalize(string email)
    {
        return email.Trim().ToLowerInvariant();
    }
}
