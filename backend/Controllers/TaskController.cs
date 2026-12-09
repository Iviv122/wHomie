using Microsoft.AspNetCore.Mvc;

namespace wHomie.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        public async Task<string> Index()
        {
            return "Hello World";
        }
    }
}
