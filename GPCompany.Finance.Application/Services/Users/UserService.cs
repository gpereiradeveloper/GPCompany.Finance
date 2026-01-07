using AutoMapper;
using GPCompany.Finance.Application.Common.Results;
using GPCompany.Finance.Application.DTOs.User;
using GPCompany.Finance.Domain.Entities;
using GPCompany.Finance.Domain.Repositories;

namespace GPCompany.Finance.Application.Services.Users
{
    public class UserService : IUserService
    {
        private readonly IMapper _mapper;
        private readonly IUserRepository _userRepository;

        public UserService(
            IMapper mapper,
            IUserRepository userRepository
            )
        {
            _mapper = mapper;
            _userRepository = userRepository;
        }

        public async Task<Result<UserDTO>> CreateUserAsync(UserDTO dto, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = _mapper.Map<User>(dto);

                await _userRepository.CreateAsync(user, cancellationToken);

                return Result<UserDTO>.Success(_mapper.Map<UserDTO>(user), ResultStatus.Created);
            }
            catch (Exception ex)
            {
                return Result<UserDTO>.Failure(
                   ResultStatus.UnexpectedError,
                   new Error(
                       "USR_999",
                       $"Erro inesperado ao criar usuário: {ex.Message}",
                       ErrorType.Unexpected)
                   ); 
            }
        }

        public async Task<Result<UserDTO>> GetUserByIdAsync(Guid? id, CancellationToken cancellationToken = default)
        {
            try
            {
                if(!id.HasValue || id == Guid.Empty)
                    {
                    return Result<UserDTO>.Failure(
                        ResultStatus.ValidationError,
                        new Error(
                            "USR_400",
                            "ID do usuário inválido.",
                            ErrorType.Validation)
                        );
                }
                var user = await _userRepository.GetByIdAsync(id.Value, cancellationToken);
                if (user == null)
                {
                    return Result<UserDTO>.Failure(
                        ResultStatus.NotFound,
                        new Error(
                            "USR_404",
                            "Usuário não encontrado.",
                            ErrorType.NotFound)
                        );
                }
                return Result<UserDTO>.Success(_mapper.Map<UserDTO>(user));
            }
            catch (Exception ex)
            {
                return Result<UserDTO>.Failure(
                   ResultStatus.UnexpectedError,
                   new Error(
                       "USR_999",
                       $"Erro inesperado ao obter usuário: {ex.Message}",
                       ErrorType.Unexpected)
                   );
            }
        }

        public async Task<Result<UserDTO>> GetUserByUserNameOrEmailAsync(string username, CancellationToken cancellationToken = default)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(username))
                {
                    return Result<UserDTO>.Failure(
                        ResultStatus.ValidationError,
                        new Error(
                            "USR_400",
                            "Email or username invalid.",
                            ErrorType.Validation)
                        );
                }
                var user = await _userRepository.GetByEmailOrUsernameAsync(username, cancellationToken);
                if (user == null)
                {
                    return Result<UserDTO>.Failure(
                        ResultStatus.NotFound,
                        new Error(
                            "USR_404",
                            "User not found.",
                            ErrorType.NotFound)
                        );
                }
                return Result<UserDTO>.Success(_mapper.Map<UserDTO>(user));
            }
            catch (Exception ex)
            {
                return Result<UserDTO>.Failure(
                   ResultStatus.UnexpectedError,
                   new Error(
                       "USR_999",
                       $"Erro inesperado ao obter usuário: {ex.Message}",
                       ErrorType.Unexpected)
                   );
            }
        }
    }
}
