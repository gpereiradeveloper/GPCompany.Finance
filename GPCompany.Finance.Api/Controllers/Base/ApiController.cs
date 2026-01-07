using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GPCompany.Finance.Api.Controllers.Base
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]
    public class ApiController : ControllerBase
    {
    }
}
