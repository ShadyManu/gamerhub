using Application.Commons.Interfaces.Repositories.User;
using Application.Dto.Chat;
using Domain.Entities.User;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.Repositories.User;

public class UserRepository(ApplicationDbContext context) 
    : BaseRepository<UserEntity>(context), IUserRepository
{
    public async Task<List<Guid>> GetAllUserIdsFromEmailsAsync(List<string> userEmails)
    {
        var lowercaseEmails = userEmails.Select(e => e.ToLower()).ToList();
        return await Queryable()
            .Where(e => lowercaseEmails.Contains(e.Email.ToLower()))
            .Select(e => e.Id)
            .ToListAsync();
    }

    public async Task<List<Guid>> GetAllUserIdsFromUsernamesAsync(List<string> usernames)
    {
        var lowercaseUsernames = usernames.Select(e => e.ToLower()).ToList();
        return await Queryable()
            .Where(e => lowercaseUsernames.Contains(e.Username.ToLower()))
            .Select(e => e.Id)
            .ToListAsync();
    }

    public async Task<List<(Guid UserId, string UserEmail)>> GetUsersIdsAndEmailsByEmailsAsync(List<string> emails)
    {
        var lowercaseEmails = emails.Select(e => e.ToLower()).ToList();
        var idsAndEmails = await Queryable()
            .Where(e => lowercaseEmails.Contains(e.Email.ToLower()))
            .Select(u => new { u.Id, u.Email })
            .ToListAsync();
        
        return idsAndEmails.Select(e => (e.Id, e.Email!)).ToList();
    }

    public async Task<List<(Guid UserId, string UserEmail)>> GetUsersIdsAndEmailsByIdsAsync(List<Guid> userIds)
    {
        var idsAndEmails = await Queryable()
            .Where(e => userIds.Contains(e.Id))
            .Select(u => new { u.Id, u.Email })
            .ToListAsync();
        
        return idsAndEmails.Select(e => (e.Id, e.Email!)).ToList();
    }

    public async Task<List<(Guid UserId, string Username)>> GetUsersIdsAndUsernamesByIdsAsync(List<Guid> userIds)
    {
        var idsAndEmails = await Queryable()
            .Where(e => userIds.Contains(e.Id))
            .Select(u => new { u.Id, u.Username })
            .ToListAsync();
        
        return idsAndEmails.Select(e => (e.Id, e.Username!)).ToList();
    }

    public async Task<(Guid UserId, string Username)?> GetUserIdAndUsernameByIdsAsync(Guid userId, CancellationToken cancellationToken)
    {
        var idAndEmail = await Queryable()
            .Select(u => new { u.Id, u.Username })
            .SingleOrDefaultAsync(e => e.Id.Equals(userId), cancellationToken);

        return idAndEmail is not null
            ? (idAndEmail.Id, idAndEmail.Username)
            : null;
    }

    public async Task<List<SessionUserDto>> GetSessionUsersByUsernamesAsync(List<string> usernames, CancellationToken cancellationToken)
    {
        return await Queryable()
            .AsNoTracking()
            .Where(e => usernames.Contains(e.Username.ToLower()))
            .Include(e => e.FileResources)
            .Select(e => new SessionUserDto
            {
                Username = e.Username,
                ProfilePicture = e.FileResources.FirstOrDefault() != null
                    ? e.FileResources.FirstOrDefault()!.Url
                    : null
            })
            .ToListAsync(cancellationToken);
    }
}