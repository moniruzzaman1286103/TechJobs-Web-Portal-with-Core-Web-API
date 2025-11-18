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
   public class Blog
   {
      [Key]
      public int BlogID { get; set; }

      [Required, StringLength(255)]
      public string Title { get; set; } = string.Empty;

      [Required]
      public string Content { get; set; } = string.Empty;

      public int? UserID { get; set; }

      [ForeignKey("UserID")]
      public virtual User? User { get; set; }

      public DateTime CreatedAt { get; set; } = DateTime.Now;

      public virtual ICollection<BlogVideo>? BlogVideos { get; set; } = new List<BlogVideo>();
   }
}
