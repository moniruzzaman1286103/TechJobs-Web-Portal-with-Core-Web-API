using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechJobs.Models
{
   public class Role
   {
      [Key]
      public int RoleId { get; set; }

      [StringLength(50)]
      public string RoleName { get; set; } = default!;

      public virtual ICollection<User> Users { get; set; } = new List<User>();
   }
}
