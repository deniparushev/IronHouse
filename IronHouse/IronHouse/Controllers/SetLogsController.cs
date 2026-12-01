using System.Security.Claims;
using IronHouse.Models;
using IronHouse.Services.Contracts;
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
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SetLog setLog)
        {
            if (!await _setLogService.WorkoutBelongsToUserAsync(setLog.WorkoutLogId, GetUserId()))
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                ViewBag.WorkoutLogId = setLog.WorkoutLogId;
                ViewBag.Exercises = new SelectList(await _exerciseService.GetAllAsync(), "Id", "Name", setLog.ExerciseId);
                return View(setLog);
            }

            await _setLogService.CreateAsync(setLog);
            return RedirectToAction("Details", "WorkoutLogs", new { id = setLog.WorkoutLogId });
        }
    }
}