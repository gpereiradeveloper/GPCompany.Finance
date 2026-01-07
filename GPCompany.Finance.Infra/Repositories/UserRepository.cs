using GPCompany.Finance.Domain.Entities;
using GPCompany.Finance.Domain.Repositories;
using GPCompany.Finance.Infra.Persistence;
using GPCompany.Finance.Infra.Repositories.Configuration;
using Microsoft.EntityFrameworkCore;

namespace GPCompany.Finance.Infra.Repositories
{
    public class UserRepository : BaseRepository<User> , IUserRepository
    {
        public UserRepository(EFContext context) : base(context)
        {
        }

        public async Task<User?> GetByEmailOrUsernameAsync(string username, CancellationToken cancellationToken = default)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.UserName == username || u.Email == username, cancellationToken);
        }
    }
}
