using GYM01.Entities;
using System.Linq.Expressions;

namespace GymManagement.Reposotieres.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);
        Task<Member?> GetByIdAsync(int Id, CancellationToken ct = default);
        Task<int> AddAsync(Member entity, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
        Task<int> DeleteAsync(Member member , CancellationToken ct = default);
        Task<bool> CheckEmailPhoneAsync(Expression<Func<Member, bool>> exp, CancellationToken ct = default);
        Task<Member?> GetFirstOrDefault(Expression<Func<Member, bool>> exp, CancellationToken ct = default);
    }
}
