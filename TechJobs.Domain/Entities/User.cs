using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Text.Json.Serialization;
using TechJobs.Domain.Entities;

namespace TechJobs.Models
{
   public class User
   {
      [Key]
      public int UserId { get; set; }

      [Required, StringLength(50)]
      public  string? FirstName { get; set; } =default!;

      [Required, StringLength(50)]
      public  string? LastName { get; set; }=  default!;

      [Required, StringLength(50)]
      [EmailAddress]
      public  string Email { get; set; } = default!;

      [JsonIgnore]
      [Required, StringLength(255)]
      public  string PasswordHash { get; set; }= default!;

      [StringLength(20)]
      public  string? Phone { get; set; } = string.Empty;

      public string? RefeshToken { get; set; } = string.Empty;

      public DateTime? RefreshTokenExpiryTme { get; set; }


      [Required]
      [Column("RoleId")]
      public int RoleId { get; set; } 

      public virtual Role? Role { get; set; } = default!;

      public DateTime CreatedAt { get; set; } = DateTime.Now;

      public virtual ICollection<Review>? Reviews { get; set; } = new List<Review>();
      public virtual ICollection<Blog> Blogs { get; set; } = new List<Blog>();
    }
}
