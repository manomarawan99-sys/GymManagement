using GYM01.Contexts;
using GYM01.Entities;
using GymManagement.Reposotieres.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagement.Reposotieres.Classes
{
    public class SessionRepository : ISessionRepository
    {
        private readonly GymDbContext dbContext;

        public SessionRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<bool> AnyAsync(Expression<Func<Sessions, bool>> exp, CancellationToken ct = default)
        {
            return await dbContext.Sessions.AnyAsync(exp, ct);
        }
    }
}
