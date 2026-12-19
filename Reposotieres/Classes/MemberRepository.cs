using GYM01.Contexts;
using GYM01.Entities;
using GymManagement.Reposotieres.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagement.Reposotieres.Classes
{
    public class MemberRepository : GenaricRepository<Member> , IMemberRepository
    {
        private readonly GymDbContext dbContext;

        // Inject DbContext From The Container
        public MemberRepository(GymDbContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }

    }
}
