using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechJobs.Application.Interfaces;
using TechJobs.Domain.Entities;
using TechJobs.Infrastructure.Data;
using TechJobs.Infrastructure.Repositories;
using TechJobs.Models;

namespace TechJobs.Infrastructure.UnitOfWork
{
   public class UnitOfWork : IUnitOfWork
   {
      private readonly TechJobsDbContext _db ;

      public IGenericRepository<Role> Roles { get; private set; }
      public IGenericRepository<User> Users { get; private set; }

      public IGenericStoredProcedureRepository<Blog> BlogSpRepository { get; private set; }
      public IGenericStoredProcedureRepository<BlogVideo> BlogVideoSpRepository { get; private set; }
      public IGenericStoredProcedureRepository<Review> ReviewSpRepository { get; private set; }


      public UnitOfWork(TechJobsDbContext db)
      {
         _db = db;

         Roles = new GenericRepository<Role>(_db);
         Users = new GenericRepository<User>(_db);
         
          BlogSpRepository = new GenericStoredProcedureRepository<Blog>(_db);
         BlogVideoSpRepository = new GenericStoredProcedureRepository<BlogVideo>(_db);
         ReviewSpRepository = new GenericStoredProcedureRepository<Review>(_db); 

      }

      public async Task SaveAsync()
      {
         await _db.SaveChangesAsync();
      }
   }
}
