using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TechJobs.Application.Interfaces;
using TechJobs.Domain.Entities;

namespace TechJobs.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlogController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public BlogController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var blogs = await _unitOfWork.BlogSpRepository.ExecuteStoredProcedureAsync("spGetAllBlog");
            return Ok(blogs);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var blogs = await _unitOfWork.BlogSpRepository.ExecuteStoredProcedureAsync("spGetBlogById", new { BlogID = id });
            var blog = blogs.FirstOrDefault();
            if (blog == null)
                return NotFound();
            return Ok(blog);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] Blog blog)
        {
            await _unitOfWork.BlogSpRepository.ExecuteNonQueryStoredProcedureAsync("spAddBlog", new { blog.Title, blog.Content, blog.UserID });
            return CreatedAtAction(nameof(Get), new { id = blog.BlogID }, blog);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Blog blog)
        {
            if (id != blog.BlogID)
                return BadRequest("ID mismatch");
            await _unitOfWork.BlogSpRepository.ExecuteNonQueryStoredProcedureAsync("spUpdateBlog", new { blog.BlogID, blog.Title, blog.Content, blog.UserID });
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _unitOfWork.BlogSpRepository.ExecuteNonQueryStoredProcedureAsync("spDeleteBlog", new { BlogID = id });
            return NoContent();
        }
    }
}
