using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechJobs.Domain.Entities
{
   public class Course
   {
      public int CourseId { get; set; }

      [Required, StringLength(200)]
      public string CourseTitle { get; set; } = string.Empty;

      [StringLength(1000)]
      public string CourseDescription { get; set; } = string.Empty;

      public virtual ICollection<Review>? Reviews { get; set; }

   }
}
