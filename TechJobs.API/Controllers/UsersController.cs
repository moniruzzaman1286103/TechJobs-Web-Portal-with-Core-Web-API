using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TechJobs.Application.DTOs;
using TechJobs.Application.Interfaces;
using TechJobs.Models;

namespace TechJobs.API.Controllers
{
   [Route("api/[controller]")]
   [ApiController]
   public class UsersController : ControllerBase
   {
      private readonly IUnitOfWork _unitOfWork;

      public UsersController(IUnitOfWork unitOfWork)
      {
         _unitOfWork = unitOfWork;
      }

      [Authorize(Roles = "Admin")]
      [HttpGet]
      public async Task<IActionResult> GetAll()
      {
         try
         {
            var data = await _unitOfWork.Users.GetAllAsync(includeProperties: "Role");
            return Ok(data);
         }
         catch (Exception ex)
         {
            return StatusCode(500, $"Internal Server Error: {ex.Message}");
         }
      }

      // GET: api/Users/5
      [HttpGet("{id}")]
      public async Task<IActionResult> Get(int id)
      {
         var user = await _unitOfWork.Users.GetAsync(a => a.UserId == id, includeProperties: "Role");

         if (user == null)
            return NotFound();

         return Ok(user);
      }

      // PUT: api/Users/5
      [HttpPut("{id}")]
      public async Task<IActionResult> Put(int id, [FromBody] UserDto userDto)
      {
         if (id != userDto.UserId)
            return BadRequest("ID mismatch");

         var existing = await _unitOfWork.Users.GetAsync(a => a.UserId == id);
         if (existing == null)
            return NotFound();

         var emailInUse = await _unitOfWork.Users
             .ExistsAsync(u => u.Email == userDto.Email && u.UserId != userDto.UserId);

         if (emailInUse)
         {
            return Conflict("Email is already in use by another user.");
         }

         existing.RoleId = userDto.RoleId;
         existing.FirstName = userDto.FirstName;
         existing.LastName = userDto.LastName;
         existing.Email = userDto.Email;
         existing.Phone = userDto.Phone;

         if (!string.IsNullOrWhiteSpace(userDto.Password))
         {
            existing.PasswordHash = new PasswordHasher<User>().HashPassword(existing, userDto.Password);
         }

         _unitOfWork.Users.Update(existing);
         await _unitOfWork.SaveAsync();

         return NoContent();
      }

      // DELETE: api/Users/5
      [HttpDelete("{id}")]
      public IActionResult Delete(int id)
      {
         var user = _unitOfWork.Users.GetAsync(a => a.UserId == id).Result;
         if (user == null)
            return NotFound();

         _unitOfWork.Users.Delete(user);
         _unitOfWork.SaveAsync();

         return NoContent();
      }

   }
}
