using GymManagement.Services.Classes;
using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.MemberShip;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagement.Controllers
{
    public class MemberShipController : Controller
    {
        private readonly IMemberShipService memberShipService;

        public MemberShipController(IMemberShipService memberShipService)
        {
            this.memberShipService = memberShipService;
        }

        #region Get All MemberShips
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var memberships = await memberShipService.GetAllMembershipAsync(ct);
            return View(memberships);
        }

        #endregion

        #region Crate MemberShip

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            ViewBag.Members = new SelectList(await memberShipService.GetMembersForDropDownAsync(ct), "Id", "Name");
            ViewBag.Plans = new SelectList(await memberShipService.GetPlansForDropDownAsync(ct), "Id", "Name");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberShipViewModel createMembership , CancellationToken ct = default)
        {
            if (ModelState.IsValid)
            {
                var result = await memberShipService.CreateMemberShipAsync(createMembership, ct);

                if (result)
                {
                    TempData["SuccessMessage"] = "Membership Is Created";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, "Can't Create This Membership");
]            }
            return View(createMembership);
        }

        #endregion

    }
}
