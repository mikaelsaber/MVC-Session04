using GymManagementSystemGroup03.Services.Interfaces;
using GymManagementSystemGroup03.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystemGroup03.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var plans = await _planService.GetAllAsync(cancellationToken);
            return View(plans);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var updatedPlan = await _planService.GetPlanByIdAsync(id, cancellationToken);

            if (updatedPlan is null)
            {
                TempData["ErrorMessage"] = "Can't edit this plan";
                return RedirectToAction(nameof(Index));
            }

            return View(updatedPlan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdatePlanViewModel updatedPlan, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View(updatedPlan);
            }

            var res = await _planService.UpdatePlanAsync(id, updatedPlan, cancellationToken);

            if (res)
            {
                TempData["SuccessMessage"] = "Plan updated";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Plan failed to update");
                return View(updatedPlan);
            }
        }

        public async Task<IActionResult> ToggleStatus(int id, CancellationToken cancellationToken)
        {
            var res = await _planService.ToggleActivationAsync(id, cancellationToken);

            if (res)
            {
                TempData["SuccessMessage"] = "Plan updated";
            }
            else
            {
                TempData["ErrorMessage"] = "Plan failed to update";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
