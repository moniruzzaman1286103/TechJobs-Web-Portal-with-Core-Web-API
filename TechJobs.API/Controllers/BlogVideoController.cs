using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TechJobs.Application.Interfaces;
using TechJobs.Domain.Entities;

namespace TechJobs.API.Controllers
{
   [Route("api/[controller]")]
   [ApiController]
   public class BlogVideoController : ControllerBase
   {
      private readonly IUnitOfWork _unitOfWork;

      public BlogVideoController(IUnitOfWork unitOfWork)
      {
         _unitOfWork = unitOfWork;
      }

      // GET: api/BlogVideo
      [HttpGet]
      public async Task<IActionResult> GetAll()
      {
         var videos = await _unitOfWork.BlogVideoSpRepository.ExecuteStoredProcedureAsync("spGetAllBlogVideo");
         return Ok(videos);
      }

      // GET: api/BlogVideo/5
      [HttpGet("{id}")]
      public async Task<IActionResult> Get(int id)
      {
         var videos = await _unitOfWork.BlogVideoSpRepository.ExecuteStoredProcedureAsync("spGetBlogVideoById", new { BlogVideoID = id });
         var video = videos.FirstOrDefault();
         if (video == null)
            return NotFound();
         return Ok(video);
      }

      // POST: api/BlogVideo
      [HttpPost]
      public async Task<IActionResult> Add([FromBody] BlogVideo blogVideo)
      {
         await _unitOfWork.BlogVideoSpRepository.ExecuteNonQueryStoredProcedureAsync(
             "spAddBlogVideo",
             new { blogVideo.BlogID, blogVideo.VideoUrl, blogVideo.Caption }
         );
         // Optionally, you can call Get (with ID) to return the created BlogVideo
         return Ok();
      }

      // PUT: api/BlogVideo/5
      [HttpPut("{id}")]
      public async Task<IActionResult> Update(int id, [FromBody] BlogVideo blogVideo)
      {
         if (id != blogVideo.BlogVideoID)
            return BadRequest("ID mismatch");
         await _unitOfWork.BlogVideoSpRepository.ExecuteNonQueryStoredProcedureAsync(
             "spUpdateBlogVideo",
             new { blogVideo.BlogVideoID, blogVideo.BlogID, blogVideo.VideoUrl, blogVideo.Caption }
         );
         return NoContent();
      }

      // DELETE: api/BlogVideo/5
      [HttpDelete("{id}")]
      public async Task<IActionResult> Delete(int id)
      {
         await _unitOfWork.BlogVideoSpRepository.ExecuteNonQueryStoredProcedureAsync(
             "spDeleteBlogVideo",
             new { BlogVideoID = id }
         );
         return NoContent();
      }

   }
}
