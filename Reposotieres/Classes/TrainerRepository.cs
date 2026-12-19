using GYM01.Contexts;
using GYM01.Entities;
using GymManagement.Reposotieres.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagement.Reposotieres.Classes
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly GymDbContext dbContext;

        public TrainerRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                return await dbContext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }

        public async Task<int> AddAsync(Trainer trainer, CancellationToken ct = default)
        {
            dbContext.Trainers.Add(trainer);
            return await SaveAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<Trainer, bool>> exp, CancellationToken ct = default)
        {
            return await dbContext.Trainers.AnyAsync(exp, ct);
        }

        public async Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbContext.Trainers.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Trainer?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Trainers.FindAsync([id], ct);    // [] => Ct Not a Key
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }

        public Task<int> DeleteAsync(Trainer trainer, CancellationToken ct = default)
        {
            dbContext.Trainers.Remove(trainer);
            return SaveAsync(ct);
        }
    }
}
