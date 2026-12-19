using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.Trainer;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers
{
    public class TrainerController : Controller
    {
        // Inject Service Layer
        private readonly ITrainerService trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            this.trainerService = trainerService;
        }

        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var trainers = await trainerService.GetAllTrainersAsync(ct);
            return View(trainers);
        }

        #region Create

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTrainerViewModel trainer , CancellationToken ct = default)
        {
            // Check ModelState
            if (!ModelState.IsValid) return View(trainer);

            // Call Service
            var result = await trainerService.CreateTrainerAsync(trainer, ct);

            // Error Message
            if(!result)
            {
                ModelState.AddModelError(string.Empty, "Failed To Create Trainer");
                return View(trainer);
            }
            TempData["SuccessMessage"] = "Trainer Created Successfully";
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region Edit

        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct = default)
        {
            var trainer = await trainerService.GetTrainerToUpdateAsync(id, ct);

            if(trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(trainer);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdateTrainerViewModel updateTrainer, CancellationToken ct = default)
        {
            // Validation
            if (!ModelState.IsValid) return View(updateTrainer);

            // Call Service
            var result = await trainerService.UpdateTrainerAsync(id, updateTrainer, ct);

            // Failed
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed To Update Trainer");
                return View(updateTrainer);
            }
            // Successed
            TempData["SuccessMessage"] = "Trainer Updated Successfully";
            return RedirectToAction(nameof(Index));

        }

        #endregion

        #region Details

        public async Task<ActionResult> Details(int id , CancellationToken ct = default)
        {
            var trainer = await trainerService.GetTrainerDetailsAsync(id, ct);

            if(trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(trainer);
        }

        #endregion

        #region Delete

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var trainer = await trainerService.GetTrainerToDeleteAsync(id, ct);

            // Check
            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);

        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id , CancellationToken ct = default)
        {
            var result = await trainerService.DeleteTrainerAsync(id, ct);
            if (result)
                TempData["SuccessMessage"] = "Trainer Deleted Successfully";
            else
                TempData["ErrorMessage"] = "Failed To Delete";

            return RedirectToAction(nameof(Index));
        }
        #endregion

    }
}
