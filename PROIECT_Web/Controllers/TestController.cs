using Microsoft.AspNetCore.Mvc;

namespace FoodWorld.Controllers
{
    [ApiController]
    [Route("api/test")]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("TEST FUNCTIONEAZA");
        }
    }
}