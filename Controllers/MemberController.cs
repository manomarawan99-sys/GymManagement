using GymManagement.Services.Classes;
using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.Member;
using GymManagement.ViewModels.Members;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Security.Cryptography.X509Certificates;

namespace GymManagement.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService memberService;

        // Inject MemberService From The DI Container
        public MemberController(IMemberService memberService)
        {
            this.memberService = memberService;
        }

        #region Get All Members

        // BaseUrl//Member/Index -> Get All Members
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result = await memberService.GetAllMemberAsync(ct);
            return View(result);
        }

        #endregion

        #region Get Member Details

        public async Task<IActionResult> Details(int Id , CancellationToken ct = default)
        {
            var result = await memberService.GetMemberDetailsAsync(Id, ct);
            if(result is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                RedirectToAction(nameof(Index));
            }
            return View(result);
        }

        #endregion

        #region Create Member
        // Show Member Registration
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel newMember , CancellationToken ct = default)
        {
            // Check ModelState
            if (!ModelState.IsValid) return View(newMember);

            // Create
            var result = await memberService.AddAsync(newMember, ct);
            if(!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to Create New Member!");
                return View(newMember);
            }

            TempData["SuccessMessage"] = "Member Created Successfully";

            return RedirectToAction(nameof(Index));
        }


        #endregion

        #region Update Member

        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct = default)
        {
            var member = await memberService.GetMemberToUpdateAsync(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found !";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id , UpdateMemberViewModel updateMember , CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(updateMember);

            var result = await memberService.UpdateMemberAsync(id, updateMember, ct);

            if(!result)
            {
                ModelState.AddModelError(string.Empty, "Failed To Update Member");
                return View(updateMember);
            }

            TempData["SuccessMessage"] = "Member Update Successfully";
            return RedirectToAction(nameof(Index));

        }

        #endregion

        #region Delete Member

        [HttpGet]
        public async Task<IActionResult> Delete(int id , CancellationToken ct = default)
        {
            var memberVM = await memberService.GetMemberDetailsAsync(id, ct);
            if(memberVM is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(memberVM);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id , CancellationToken ct = default)
        {
            var result = await memberService.DeleteMemberAsync(id, ct);

            if(result)
            {
                TempData["SuccessMessage"] = "Member Deleted Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Can't Delete This Member";
            }

            return RedirectToAction(nameof(Index));
        }

        #endregion

    }
}
