using API.Dtos.InputDtos.Users;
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
    [Authorize]
    public class UsersController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            AppDbContext cntx = new AppDbContext();

            var items = cntx.Users.ToList();

            return Ok(items);
        }

        [HttpGet]
        [Route("{id}")]
        public IActionResult Get([FromRoute]int id)
        {
            AppDbContext cntx = new AppDbContext();

            var item = cntx.Users.FirstOrDefault(i => i.Id == id);

            if (item == null)
                return NotFound();

            return Ok(item);
        }

        [HttpPost]
        public IActionResult Post([FromBody]CreateDto model)
        {
            AppDbContext cntx = new AppDbContext();

            User item = new User();
            item.Username = model.Username;
            item.Password = model.Password;
            item.FirstName = model.FirstName;
            item.LastName = model.LastName;

            cntx.Users.Add(item);
            cntx.SaveChanges();

            return Ok(item);
        }

        [HttpPut]
        [Route("{id}")]
        public IActionResult Put([FromRoute]int id, [FromBody]UpdateDto model)
        {
            AppDbContext cntx = new AppDbContext();

            User item = cntx.Users.FirstOrDefault(i => i.Id == id);

            if (item == null)
                return NotFound();

            item.Username = model.Username;
            item.Password = model.Password;
            item.FirstName = model.FirstName;
            item.LastName = model.LastName;

            cntx.Users.Update(item);
            cntx.SaveChanges();

            return Ok(item);
        }

        [HttpDelete]
        [Route("{id}")]
        public IActionResult Delete([FromRoute] int id)
        {
            AppDbContext cntx = new AppDbContext();

            var item = cntx.Users.FirstOrDefault(i => i.Id == id);

            if (item == null)
                return NotFound();

            cntx.Users.Remove(item);
            cntx.SaveChanges();

            return Ok(item);
        }
    }
}
