using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace MySiteShared.Controllers
{
    [EnableCors("localhost")]
    public class BaseApiController: ControllerBase
    {
    }
}