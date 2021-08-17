using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace MySiteShared.Controllers
{
    [EnableCors("localhost")]
    [Produces("application/json")]
    public abstract class BaseApiController: ControllerBase
    {
    }
}