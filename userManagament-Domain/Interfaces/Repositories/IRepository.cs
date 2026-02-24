using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace userManagament_Domain.Interfaces.Repositories
{
    public interface IRepository<TEntity> :IDisposable where TEntity : class
    {
        void add(TEntity entity);
        Task<TEntity> addAsync(TEntity entity);
        Task<TEntity> updateAsync(TEntity entity);
        Task<IEnumerable<TEntity>> GetAll();
    }
}
