using System.Security.Claims;
using IronHouse.Models;
using IronHouse.Services.Contracts;
using IronHouse.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IronHouse.Controllers
{
    [Authorize]
    public class WorkoutLogsController : Controller
    {
        private readonly IWorkoutService _workoutService;

        public WorkoutLogsController(IWorkoutService workoutService)
        {
            _workoutService = workoutService;
        }

        private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        public async Task<IActionResult> Index(string? searchTerm, int pageNumber = 1)
        {
            const int pageSize = 6;
            var workoutLogs = await _workoutService.GetPaginatedByUserIdAsync(GetUserId(), searchTerm, pageNumber, pageSize);

            ViewData["CurrentSearch"] = searchTerm;

            return View(workoutLogs);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var workoutLog = await _workoutService.GetByIdWithSetsAsync(id.Value, GetUserId());
            if (workoutLog == null)
            {
                return NotFound();
            }

            return View(workoutLog);
        }

        public IActionResult Create()
        {
            return View(new WorkoutLogFormViewModel { Date = DateTime.Today });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WorkoutLogFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var workoutLog = new WorkoutLog
            {
                UserId = GetUserId(),
                Date = model.Date,
                WorkoutType = model.WorkoutType,
                Duration = model.Duration,
                CaloriesBurned = model.CaloriesBurned,
                Notes = model.Notes
            };

            await _workoutService.CreateAsync(workoutLog);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var workoutLog = await _workoutService.GetByIdAsync(id.Value, GetUserId());
            if (workoutLog == null)
            {
                return NotFound();
            }

            var model = new WorkoutLogFormViewModel
            {
                Id = workoutLog.Id,
                Date = workoutLog.Date,
                WorkoutType = workoutLog.WorkoutType,
                Duration = workoutLog.Duration,
                CaloriesBurned = workoutLog.CaloriesBurned,
                Notes = workoutLog.Notes
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, WorkoutLogFormViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var existingWorkout = await _workoutService.GetByIdAsync(id, GetUserId());
            if (existingWorkout == null)
            {
                return NotFound();
            }

            existingWorkout.Date = model.Date;
            existingWorkout.WorkoutType = model.WorkoutType;
            existingWorkout.Duration = model.Duration;
            existingWorkout.Notes = model.Notes;
            existingWorkout.CaloriesBurned = model.CaloriesBurned;

            try
            {
                await _workoutService.UpdateAsync(existingWorkout);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _workoutService.ExistsAsync(model.Id, GetUserId()))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var workoutLog = await _workoutService.GetByIdAsync(id.Value, GetUserId());
            if (workoutLog == null)
            {
                return NotFound();
            }

            return View(workoutLog);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _workoutService.DeleteAsync(id, GetUserId());
            return RedirectToAction(nameof(Index));
        }
    }
}