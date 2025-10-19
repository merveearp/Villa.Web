using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Villa.DataAccessLayer.Abstract
{
    public interface IGenericDal<T> where T : class
    {
        Task CreateAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(ObjectId id);
        Task<List<T>> GetListAsync();
        Task<List<T>> GetFilterListAsync(Expression<Func<T, bool>> predicate);
        Task<T> GetByIdAsync(ObjectId id);    
        Task<int> CountAsync();
    }
}
