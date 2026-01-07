using GPCompany.Finance.Api.Controllers.Base;
using GPCompany.Finance.Api.Utils;
using GPCompany.Finance.Application.Common.Results;
using GPCompany.Finance.Application.DTOs.User;
using GPCompany.Finance.Application.Services.Users;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GPCompany.Finance.Api.Controllers
{
    public class UserController : ApiController
    {
        private readonly ILogger<UserController> _logger;
        private readonly IUserService _userService;

        public UserController(
            ILogger<UserController> logger,
            IUserService userService
            )
        {
            _logger = logger;
            _userService = userService;
        }

        #region get
        [HttpGet("user/{id:guid}")]
        public async Task<IActionResult> GetUserById([FromRoute] Guid? id,  CancellationToken cancellationToken)
        {
            var result = await _userService.GetUserByIdAsync(id.Value, cancellationToken);
            if (!result.IsSuccess)
                return StatusCode(result.Status.ToHttpStatusCode(), result);
            if (result.Status == ResultStatus.NoContent)
                return NoContent();
            return StatusCode(result.Status.ToHttpStatusCode(), result.Value);
        }

        [HttpGet("user/username/{username}")]
        public async Task<IActionResult> GetUserByUsername([FromRoute] string username, CancellationToken cancellationToken)
        {
            var result = await _userService.GetUserByUserNameOrEmailAsync(username, cancellationToken);
            if (!result.IsSuccess)
                return StatusCode(result.Status.ToHttpStatusCode(), result);
            if (result.Status == ResultStatus.NoContent)
                return NoContent();
            return StatusCode(result.Status.ToHttpStatusCode(), result.Value);
        }
        #endregion

        #region post
        [HttpPost("user")]
        public async Task<IActionResult> CreateUser([FromBody] UserDTO dto, CancellationToken cancellationToken)
        {
            var result = await _userService.CreateUserAsync(dto, cancellationToken);

            if (!result.IsSuccess)
                return StatusCode(result.Status.ToHttpStatusCode(), result);

            if (result.Status == ResultStatus.NoContent)
                return NoContent();

            return StatusCode(result.Status.ToHttpStatusCode(), result.Value);  
        }
        #endregion
    }
}
