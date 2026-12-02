using GYM01.Contexts;
using GYM01.Entities;
using GymManagement.Reposotieres.Classes;
using GymManagement.Reposotieres.Interfaces;
using GymManagement.ViewModels.Plan;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository planRepo;
        private readonly IMembershipRepository membershipRepo;

        // Depened On Abstraction [Interface] => IPlanRepository
        public PlanController(IPlanRepository planRepo , IMembershipRepository membershipRepo)
        {
            this.planRepo = planRepo;
            this.membershipRepo = membershipRepo;
        }

        // BaseUrl/Plan/Index
        public async Task<IActionResult> Index()
        {
            var Plans = await planRepo.GetAllAsync();

            var PlansVM = Plans.Select(P => new PlanViewModel()
            {
                Id = P.Id,
                Name = P.Name,
                Description = P.Description,
                DurationDays = P.DurationDays,
                Price = P.Price,
                IsActive = P.IsActive
            });

            return View(PlansVM);
        }

        [HttpGet]
       public async Task<IActionResult> Edit(int Id , CancellationToken ct)
        {
            // Get Plan From Database
            var Plan = await planRepo.GetPlanByIdAsync(Id , ct);
            if(Plan is null || !Plan.IsActive)
            {
                // Error Message
                return RedirectToAction(nameof(Index));
            }

            // Check If Plan Have Current MemberShip
            var HasMembership = await membershipRepo.AnyAsync(M => M.PlanId == Id && M.EndDate > DateTime.Now);
            if(HasMembership)
            {
                // Error Message
                return RedirectToAction(nameof(Index));
            }

            // Index
            // Cast From Plan => PlanViewModel [Manual Mapping]
            EditPlanViewModel PlanVM = new EditPlanViewModel()
            {
                Name = Plan.Name,
                Description = Plan.Description,
                DurationDays = Plan.DurationDays,
                Price = Plan.Price
            };

            return View(PlanVM);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int Id , EditPlanViewModel plan, CancellationToken ct) 
        {
            var planDB = await planRepo.GetPlanByIdAsync(Id , ct);

            if (!ModelState.IsValid) return View(plan);

            if (planDB is null || !planDB.IsActive)
            {
                // Error Message
                return RedirectToAction(nameof(Index));
            }

            // Check If Plan Have Current MemberShip
            var HasMembership = await membershipRepo.AnyAsync(M => M.PlanId == Id && M.EndDate > DateTime.Now);
            if (HasMembership)
            {
                // Error Message
                return RedirectToAction(nameof(Index));
            }

            // Plan Ready to Update
            // Apply Update
            planDB.Price = plan.Price;
            planDB.DurationDays = plan.DurationDays;
            planDB.Description = plan.Description;
            planDB.UpdatedAt = DateTime.Now;

            // Update Local -> App
            // Update on DB -> SaveChanges

            var result = await planRepo.UpdateAsync(ct);
            if(result > 0)
            {
                // Success Message
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Failed to Update Plan , Try again later...");
            return View(plan);

        }
    }
}
