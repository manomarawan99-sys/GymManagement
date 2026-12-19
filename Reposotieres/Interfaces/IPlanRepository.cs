using GYM01.Entities;
using System.Linq.Expressions;

namespace GymManagement.Reposotieres.Interfaces
{
    public interface IPlanRepository
    {
        // GetAll Plans
        Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan , bool>>? exp , CancellationToken ct = default);

        // Get Plan By Id
        Task<Plan?> GetPlanByIdAsync(int Id, CancellationToken ct = default);

        // Update Plan
        Task<int> UpdateAsync(CancellationToken ct = default);

    }
}
