using GYM01.Contexts;
using GYM01.Entities;
using GymManagement.Reposotieres.Classes;
using GymManagement.Reposotieres.Interfaces;
using GymManagement.Services.Classes;
using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.Plan;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService planService;

        // Depened On Abstraction [Interface] => IPlanRepository
        public PlanController(IPlanService planService)
        {
            this.planService = planService; // DI Container
        }


        #region Get All Plans
        public async Task<IActionResult> Index(CancellationToken ct)
        {

            var plansVM = await planService.GetAllPlanAsync(ct);

            return View(plansVM);
        }
        #endregion

        #region Edit Plans

        [HttpGet]
        public async Task<IActionResult> Edit(int Id, CancellationToken ct)
        {
            var planVM = await planService.GetPlantoUpdateAsync(Id, ct);
            if(planVM is null)
            {
                TempData["ErrorMessage"] = "This Plan Can't be Updated";
                return RedirectToAction(nameof(Index));
            }
            return View(planVM);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int Id, EditPlanViewModel plan, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(plan);

            var result = await planService.UpdatePlaneAsync(Id, plan, ct);
            if(result)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError("", "Failed to Update Plan , Try again later...");
                return View(plan);
            } 

        }

        #endregion

        #region Active & Deactive Plan

        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int Id , CancellationToken ct = default)
        {
            var result = await planService.ToggelActivationAsync(Id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Status Changed Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to Change Plan Status";
            }

            return RedirectToAction(nameof(Index));
        }

        #endregion

    }
}
