using GPCompany.Finance.Application.Common.Results;
using GPCompany.Finance.Application.DTOs.User;

namespace GPCompany.Finance.Application.Services.Users
{
    public interface IUserService
    {
        Task<Result<UserDTO>> CreateUserAsync(UserDTO dto, CancellationToken cancellationToken = default);
        Task<Result<UserDTO>> GetUserByIdAsync(Guid? id, CancellationToken cancellationToken = default);
        Task<Result<UserDTO>> GetUserByUserNameOrEmailAsync(string username, CancellationToken cancellationToken = default);
    }
}
