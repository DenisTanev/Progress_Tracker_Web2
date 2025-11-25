using API.Dtos.InputDtos.Projects;
using Common.Entities;
using Common.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Specialized;
using System.Linq;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProjectsController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            AppDbContext cntx = new AppDbContext();

            int loggedUserId =
                Convert.ToInt32(this.User.FindFirst("LoggedUserId").Value);


            var items = cntx.Projects
                                .Where(i => i.OwnerId == loggedUserId)
                                .ToList();

            return Ok(items);
        }

        [HttpPost]
        public IActionResult Post([FromBody] CreateDto model)
        {
            AppDbContext cntx = new AppDbContext();

            Project item = new Project();

            int loggedUserId =
                Convert.ToInt32(this.User.FindFirst("LoggedUserId").Value);

            item.OwnerId = loggedUserId;
            item.Title = model.Title;
            item.Description = model.Description;

            cntx.Projects.Add(item);
            cntx.SaveChanges();

            return Ok(item);
        }

        [HttpPut]
        [Route("{id}")]
        public IActionResult Put([FromRoute] int id, [FromBody] UpdateDto model)
        {
            AppDbContext cntx = new AppDbContext();

            int loggedUserId =
                Convert.ToInt32(this.User.FindFirst("LoggedUserId").Value);

            Project item = cntx.Projects.FirstOrDefault(i => i.Id == id);

            if (item == null)
                return NotFound();

            if (item.OwnerId != loggedUserId)
                return Forbid();

            item.Title = model.Title;
            item.Description = model.Description;

            cntx.Projects.Update(item);
            cntx.SaveChanges();

            return Ok(item);
        }

        [HttpDelete]
        [Route("{id}")]
        public IActionResult Delete([FromRoute] int id)
        {
            AppDbContext cntx = new AppDbContext();

            int loggedUserId =
                Convert.ToInt32(this.User.FindFirst("LoggedUserId").Value);

            var item = cntx.Projects.FirstOrDefault(i => i.Id == id);

            if (item == null)
                return NotFound();

            if (item.OwnerId != loggedUserId)
                return Forbid();

            cntx.Projects.Remove(item);
            cntx.SaveChanges();

            return Ok(item);
        }

        [HttpGet]
        [Route("members/{id}")]
        public IActionResult ProjectMembers([FromRoute]int id)
        {
            AppDbContext cntx = new AppDbContext();

            int loggedUserId =
                Convert.ToInt32(this.User.FindFirst("LoggedUserId").Value);

            var project = cntx.Projects.FirstOrDefault(i => i.Id == id);
            
            if (project == null)
                return NotFound();

            if (project.OwnerId != loggedUserId)
                return Forbid();

            var items = cntx.ProjectMembers
                                    .Where(i => i.ProjectId == id)
                                    .ToList();

            return Ok(items);
        }

        [HttpPost]
        [Route("members")]
        public IActionResult GrantMembership([FromBody] ProjectMemberDto model)
        {
            AppDbContext cntx = new AppDbContext();

            int loggedUserId =
                Convert.ToInt32(this.User.FindFirst("LoggedUserId").Value);

            User user = cntx.Users.FirstOrDefault(i => i.Id == model.UserId);
            Project project = cntx.Projects.FirstOrDefault(i => i.Id == model.ProjectId);

            if (user == null || project == null)
                return NotFound();

            if (project.OwnerId != loggedUserId)
                return Forbid();

            ProjectMember item = new ProjectMember();
            item.UserId = model.UserId;
            item.ProjectId = model.ProjectId;

            cntx.ProjectMembers.Add(item);
            cntx.SaveChanges();

            return Ok(item);
        }

        [HttpDelete]
        [Route("members")]
        public IActionResult RevokeMembership([FromBody] ProjectMemberDto model)
        {
            AppDbContext cntx = new AppDbContext();

            int loggedUserId =
                Convert.ToInt32(this.User.FindFirst("LoggedUserId").Value);

            User user = cntx.Users.FirstOrDefault(i => i.Id == model.UserId);
            Project project = cntx.Projects.FirstOrDefault(i => i.Id == model.ProjectId);

            if (user == null || project == null)
                return NotFound();

            if (project.OwnerId != loggedUserId)
                return Forbid();

            ProjectMember item = cntx.ProjectMembers.FirstOrDefault(
                                                        i =>
                                                            i.UserId == model.UserId &&
                                                            i.ProjectId == model.ProjectId);

            cntx.ProjectMembers.Remove(item);
            cntx.SaveChanges();

            return Ok(item);
        }
    }
}
