using API.Services;
using Common.Entities;
using Common.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        [HttpPost]
        [Route("token")]
        public IActionResult CreateToken([FromQuery]string username, [FromQuery] string password)
        {
            AppDbContext cntx = new AppDbContext();
            User loggedUser = cntx.Users.FirstOrDefault(
                                                i =>
                                                    i.Username == username &&
                                                    i.Password == password);

            if (loggedUser == null)
                return NotFound();

            AuthenticationService authService = new AuthenticationService();
            string token = authService.CreateJwtToken(loggedUser);

            return Ok(new
            {
                token = token
            });
        }
    }
}
