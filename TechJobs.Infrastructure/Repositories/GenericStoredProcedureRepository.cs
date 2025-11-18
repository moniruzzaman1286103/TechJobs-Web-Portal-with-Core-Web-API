using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using TechJobs.Application.Interfaces;
using TechJobs.Infrastructure.Data;

namespace TechJobs.Infrastructure.Repositories
{
    public class GenericStoredProcedureRepository<T> : IGenericStoredProcedureRepository<T> where T : class, new()
    {
        private readonly TechJobsDbContext _context;

        public GenericStoredProcedureRepository(TechJobsDbContext context)
        {
            _context = context;
        }


        private static SqlParameter[] GetSqlParameters(object parameters)
        {
            if (parameters == null)
                return Array.Empty<SqlParameter>();

            var paramList = new List<SqlParameter>();
            foreach (PropertyInfo prop in parameters.GetType().GetProperties())
            {
                var value = prop.GetValue(parameters) ?? DBNull.Value;
                paramList.Add(new SqlParameter("@" + prop.Name, value));
            }
            return paramList.ToArray();
        }

        public async Task<IEnumerable<T>> ExecuteStoredProcedureAsync(string storedProc, object parameters = null)
        {
            var sqlParams = GetSqlParameters(parameters);
            var sql = $"EXEC {storedProc} " + string.Join(", ", sqlParams.Select(p => p.ParameterName));
            return await _context.Set<T>().FromSqlRaw(sql, sqlParams).ToListAsync();
        }

        public async Task<int> ExecuteNonQueryStoredProcedureAsync(string storedProc, object parameters = null)
        {
            var sqlParams = GetSqlParameters(parameters);
            var sql = $"EXEC {storedProc} " + string.Join(", ", sqlParams.Select(p => p.ParameterName));
            return await _context.Database.ExecuteSqlRawAsync(sql, sqlParams);
        }
    }
}
