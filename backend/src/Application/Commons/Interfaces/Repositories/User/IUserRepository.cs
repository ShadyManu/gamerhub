using Application.Dto.Chat;
using Domain.Entities.User;

namespace Application.Commons.Interfaces.Repositories.User;

public interface IUserRepository : IRepository<UserEntity>
{
    Task<List<Guid>> GetAllUserIdsFromEmailsAsync(List<string> userEmails);
    Task<List<Guid>> GetAllUserIdsFromUsernamesAsync(List<string> usernames);
    Task<List<(Guid UserId, string UserEmail)>> GetUsersIdsAndEmailsByEmailsAsync(List<string> emails);
    Task<List<(Guid UserId, string UserEmail)>> GetUsersIdsAndEmailsByIdsAsync(List<Guid> userIds);
    Task<List<(Guid UserId, string Username)>> GetUsersIdsAndUsernamesByIdsAsync(List<Guid> userIds);
    Task<(Guid UserId, string Username)?> GetUserIdAndUsernameByIdsAsync(Guid userId, CancellationToken cancellationToken);
    Task<List<SessionUserDto>> GetSessionUsersByUsernamesAsync(List<string> usernames, CancellationToken cancellationToken);
}