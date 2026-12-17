using Microsoft.EntityFrameworkCore;
using Npgsql;
using Watchtower.Application.Common.Exceptions;
using Watchtower.Application.Common.Interfaces;
using Watchtower.Domain.Entities;

namespace Watchtower.Infrastructure.Persistence.Repositories;

public sealed class AppUserRepository : IAppUserRepository
{
    private readonly WatchtowerDbContext _db;

    public AppUserRepository(WatchtowerDbContext db)
    {
        _db = db;
    }

    public Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken)
    {
        var normalized = AppUser.NormalizeEmail(email);
        return _db.AppUsers.AnyAsync(u => u.Email == normalized, cancellationToken);
    }

    public Task<AppUser?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        _db.AppUsers.AsNoTracking().SingleOrDefaultAsync(u => u.Id == id, cancellationToken);

    public async Task AddAsync(AppUser user, CancellationToken cancellationToken)
    {
        _db.AppUsers.Add(user);

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: "IX_AppUsers_Email"
        })
        {
            throw new ConflictException("Email is already registered.");
        }
    }
    public Task<AppUser?> GetByEmailAsync(string email, CancellationToken cancellationToken)
    {
        var normalized = AppUser.NormalizeEmail(email);
        return _db.AppUsers.AsNoTracking().SingleOrDefaultAsync(u => u.Email == normalized, cancellationToken);
    }
}