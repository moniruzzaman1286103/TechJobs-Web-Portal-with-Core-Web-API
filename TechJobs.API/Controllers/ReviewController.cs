using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TechJobs.Application.Interfaces;
using TechJobs.Domain.Entities;

namespace TechJobs.API.Controllers
{
   [Route("api/[controller]")]
   [ApiController]
   public class ReviewController : ControllerBase
   {
      private readonly IUnitOfWork _unitOfWork;

      public ReviewController(IUnitOfWork unitOfWork)
      {
         _unitOfWork = unitOfWork;
      }

      [HttpGet]
      public async Task<IActionResult> GetAll()
      {
         var reviews = await _unitOfWork.ReviewSpRepository.ExecuteStoredProcedureAsync("spGetAllReview");
         return Ok(reviews);
      }

      [HttpGet("{id}")]
      public async Task<IActionResult> Get(int id)
      {
         var reviews = await _unitOfWork.ReviewSpRepository.ExecuteStoredProcedureAsync("spGetReviewById", new { ReviewID = id });
         var review = reviews.FirstOrDefault();
         if (review == null)
            return NotFound();
         return Ok(review);
      }

      [HttpPost]
      public async Task<IActionResult> Add([FromBody] Review review)
      {
         await _unitOfWork.ReviewSpRepository.ExecuteNonQueryStoredProcedureAsync("spAddReview", new
         {
            review.UserID,
            review.CourseID,
            review.Rating,
            review.ReviewText
         });

         return CreatedAtAction(nameof(Get), new { id = review.ReviewID }, review);
      }

      [HttpPut("{id}")]
      public async Task<IActionResult> Update(int id, [FromBody] Review review)
      {
         if (id != review.ReviewID)
            return BadRequest("ID mismatch");
         await _unitOfWork.ReviewSpRepository.ExecuteNonQueryStoredProcedureAsync("spUpdateReview", new
         {
            review.ReviewID,
            review.Rating,
            review.ReviewText
         });
         return NoContent();
      }

      [HttpDelete("{id}")]
      public async Task<IActionResult> Delete(int id)
      {
         await _unitOfWork.ReviewSpRepository.ExecuteNonQueryStoredProcedureAsync("spDeleteReview", new { ReviewID = id });
         return NoContent();
      }

      [HttpGet("GetReviewsByCourse/{courseId}")]
      public async Task<IActionResult> GetReviewsByCourse(int courseId)
      {
         var reviews = await _unitOfWork.ReviewSpRepository
             .ExecuteStoredProcedureAsync("spGetReviewsByCourse", new { CourseID = courseId });
         return Ok(reviews);
      }
   }
}
