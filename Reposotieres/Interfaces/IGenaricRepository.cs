using GYM01.Entities;
using System.Linq.Expressions;

namespace GymManagement.Reposotieres.Interfaces
{
    public interface IGenaricRepository<TEntity> where TEntity : BaseEntity
    {
        Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default);
        Task<TEntity> GetByIdAsync(int Id, CancellationToken ct = default);
        Task<int> AddAsync(TEntity entity, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
        Task<int> DeleteAsync(TEntity member, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<TEntity, bool>> exp, CancellationToken ct = default);
        Task<TEntity?> GetFirstOrDefault(Expression<Func<TEntity, bool>> exp, CancellationToken ct = default);
    }
}
