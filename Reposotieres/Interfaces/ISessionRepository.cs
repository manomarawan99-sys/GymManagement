using GYM01.Entities;
using System.Linq.Expressions;

namespace GymManagement.Reposotieres.Interfaces
{
    public interface ISessionRepository
    {
        Task<bool> AnyAsync(Expression<Func<Sessions, bool>> exp, CancellationToken ct = default);
    }
}
