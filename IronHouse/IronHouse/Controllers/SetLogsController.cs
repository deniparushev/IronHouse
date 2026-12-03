using System.Security.Claims;
using IronHouse.Models;
using IronHouse.Services.Contracts;
using IronHouse.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace IronHouse.Controllers
{
    [Authorize]
    public class SetLogsController : Controller
    {
        private readonly ISetLogService _setLogService;
        private readonly IExerciseService _exerciseService;

        public SetLogsController(ISetLogService setLogService, IExerciseService exerciseService)
        {
            _setLogService = setLogService;
            _exerciseService = exerciseService;
        }

        private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        public async Task<IActionResult> Create(int? workoutLogId)
        {
            if (workoutLogId == null || !await _setLogService.WorkoutBelongsToUserAsync(workoutLogId.Value, GetUserId()))
            {
                return NotFound();
            }

            ViewBag.WorkoutLogId = workoutLogId.Value;
            ViewBag.Exercises = new SelectList(await _exerciseService.GetAllAsync(), "Id", "Name");
            return View(new SetLogFormViewModel { WorkoutLogId = workoutLogId.Value });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SetLogFormViewModel model)
        {
            if (!await _setLogService.WorkoutBelongsToUserAsync(model.WorkoutLogId, GetUserId()))
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                ViewBag.WorkoutLogId = model.WorkoutLogId;
                ViewBag.Exercises = new SelectList(await _exerciseService.GetAllAsync(), "Id", "Name", model.ExerciseId);
                return View(model);
            }

            var setLog = new SetLog
            {
                WorkoutLogId = model.WorkoutLogId,
                ExerciseId = model.ExerciseId,
                WeightKg = model.WeightKg,
                Reps = model.Reps
            };

            await _setLogService.CreateAsync(setLog);
            return RedirectToAction("Details", "WorkoutLogs", new { id = model.WorkoutLogId });
        }
    }
}