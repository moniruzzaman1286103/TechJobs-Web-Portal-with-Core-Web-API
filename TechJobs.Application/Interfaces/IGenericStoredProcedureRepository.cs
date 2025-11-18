using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechJobs.Application.Interfaces
{
    public interface IGenericStoredProcedureRepository<T> where T : class, new()
    {
        Task<IEnumerable<T>> ExecuteStoredProcedureAsync(string storedProc, object parameters = null);
        Task<int> ExecuteNonQueryStoredProcedureAsync(string storedProc, object parameters = null);
    }
}
