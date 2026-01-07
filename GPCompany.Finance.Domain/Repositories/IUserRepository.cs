using GPCompany.Finance.Domain.Entities;
using GPCompany.Finance.Domain.Repositories.Configuration;

namespace GPCompany.Finance.Domain.Repositories
{
    public interface IUserRepository : IBaseRepository<User>
    {
        Task<User?> GetByEmailOrUsernameAsync(string username, CancellationToken cancellationToken = default);
    }
}
