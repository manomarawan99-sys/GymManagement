using GYM01.Entities;
using GymManagement.Reposotieres.Interfaces;
using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.Plan;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace GymManagement.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository planRepo;
        private readonly IMembershipRepository membershipRepo;

        public PlanService(IPlanRepository PlanRepo,IMembershipRepository MembershipRepo)
        {
            planRepo = PlanRepo;
            membershipRepo = MembershipRepo;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlanAsync(CancellationToken ct = default)
        {
            var Plans = await planRepo.GetAllAsync(null);

            // Cast From Plan To PlanViewModel
            var PlansVM = Plans.Select(P => new PlanViewModel()
            {
                Id = P.Id,
                Name = P.Name,
                Description = P.Description,
                DurationDays = P.DurationDays,
                Price = P.Price,
                IsActive = P.IsActive
            });

            return PlansVM;
        }
        public async Task<EditPlanViewModel?> GetPlantoUpdateAsync(int Id, CancellationToken ct = default)
        {
            // Get Plan From Database
            var Plan = await planRepo.GetPlanByIdAsync(Id, ct);
            if (Plan is null || !Plan.IsActive) return null;

            // Check If Plan Have Current MemberShip
            var HasMembership = await membershipRepo.AnyAsync(M => M.PlanId == Id && M.EndDate > DateTime.Now);
            if (HasMembership) return null;

            // Cast From Plan => PlanViewModel [Manual Mapping]
            EditPlanViewModel PlanVM = new EditPlanViewModel()
            {
                Name = Plan.Name,
                Description = Plan.Description,
                DurationDays = Plan.DurationDays,
                Price = Plan.Price
            };
            return PlanVM;
        }
        public async Task<bool> UpdatePlaneAsync(int Id, EditPlanViewModel plan, CancellationToken ct = default)
        {
            var planDB = await  planRepo.GetPlanByIdAsync(Id, ct);
            if (planDB is null || !planDB.IsActive) return false;

            var HasMembership = await membershipRepo.AnyAsync(M => M.PlanId == Id && M.EndDate > DateTime.Now);
            if (HasMembership) return false;

            planDB.Price = plan.Price;
            planDB.DurationDays = plan.DurationDays;
            planDB.Description = plan.Description;
            planDB.UpdatedAt = DateTime.Now;

            var result = await planRepo.UpdateAsync(ct);
            if(result > 0)  return true;
               return false;

        }
        public async Task<bool> ToggelActivationAsync(int Id, CancellationToken ct = default)
        {
            // Get Plan From DB
            var plan = await planRepo.GetPlanByIdAsync(Id, ct);
            if (plan is null) return false;

            var HasMembership = await membershipRepo.AnyAsync(M => M.PlanId == Id && M.EndDate > DateTime.Now);
            if(HasMembership) return false;

            // Soft Delete
            // true          false
            // false         true
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;

            // SaveChanges()
            return await planRepo.UpdateAsync(ct) > 0;
        }

    }
}
