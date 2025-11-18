using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using TechJobs.Domain.Entities;
using TechJobs.Models;

namespace TechJobs.Application.Interfaces
{
   public interface IUnitOfWork
   {
      IGenericRepository<Role> Roles { get; }
      IGenericRepository<User> Users { get; }

      IGenericStoredProcedureRepository<Blog> BlogSpRepository { get; }
      IGenericStoredProcedureRepository<BlogVideo> BlogVideoSpRepository { get; }
      IGenericStoredProcedureRepository<Review>ReviewSpRepository { get; }


      Task SaveAsync();

   }
}
