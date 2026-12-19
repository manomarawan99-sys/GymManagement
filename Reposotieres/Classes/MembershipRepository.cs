using GYM01.Contexts;
using GYM01.Entities;
using GymManagement.Reposotieres.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagement.Reposotieres.Classes
{
    public class MembershipRepository : GenaricRepository<MemberShip> , IMembershipRepository
    {
        private readonly GymDbContext dbContext;

        public MembershipRepository(GymDbContext dbContext) : base(dbContext) 
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<MemberShip>> GetAllMemberShipsWithMemberAndPlanAsync(Expression<Func<MemberShip, bool>>? exp = null, CancellationToken ct = default)
        {
            // exp -> null -> No Search
            return exp is null ?
                await dbContext.MemberShips.Include(M => M.Member).Include(P => P.plan).ToListAsync()
                :
                await dbContext.MemberShips.Include(M => M.Member).Include(P => P.plan).Where(exp).ToListAsync();
                
        }

        public async Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await dbContext.MemberShips.Where(M => M.MemberId == memberId && M.EndDate > now).MaxAsync(M => (DateTime) M.EndDate, ct);
        }
    }
}
