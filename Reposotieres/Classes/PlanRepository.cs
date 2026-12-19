using GYM01.Contexts;
using GYM01.Entities;
using GymManagement.Reposotieres.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagement.Reposotieres.Classes
{
    public class PlanRepository : IPlanRepository
    {
        // Database Connection
        //private GymDbContext dbContext = new(); // Creating Object From GymDbContext 'Manual'
        private readonly GymDbContext _dbcontext;
        public PlanRepository(GymDbContext dbContext)
        {
            _dbcontext = dbContext;
        }

        public async Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan , bool>>? exp , CancellationToken ct = default)
        {
            return exp is null ?
                await _dbcontext.Plans.AsNoTracking().ToListAsync(ct)
                :
                await _dbcontext.Plans.AsNoTracking().Where(exp).ToListAsync(ct);
        }

        public async Task<Plan?> GetPlanByIdAsync(int Id, CancellationToken ct = default)
        {
            return await _dbcontext.Plans.FindAsync([Id], ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            try
            {
                return await _dbcontext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }
    }
}
