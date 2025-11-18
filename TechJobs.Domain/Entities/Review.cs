using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechJobs.Models;

namespace TechJobs.Domain.Entities
{
   public class Review
   {
      [Key]
      public int ReviewID { get; set; }

      [Required]
      public int UserID { get; set; }

      [ForeignKey("UserID")]
      public virtual User? User { get; set; } = null!;

      [Required]
      public int CourseID { get; set; }

      [ForeignKey("CourseID")]
      public virtual Course? Course { get; set; } = null!;

      [Required]
      [Range(1, 5)]
      public int? Rating { get; set; }

      [StringLength(350)]
      public string? ReviewText { get; set; }

      public DateTime CreatedAt { get; set; } = DateTime.Now;

      
   }
}
