using System.Security.Claims;
using IronHouse.Models;
using IronHouse.Services.Contracts;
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

        public async Task<IActionResult> Index()
        {
            var workoutLogs = await _workoutService.GetAllByUserIdAsync(GetUserId());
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
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Date,WorkoutType,Duration,Notes,CaloriesBurned")] WorkoutLog workoutLog)
        {
            workoutLog.UserId = GetUserId();
            ModelState.Remove(nameof(WorkoutLog.UserId));

            if (!ModelState.IsValid)
            {
                return View(workoutLog);
            }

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

            return View(workoutLog);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Date,WorkoutType,Duration,Notes,CaloriesBurned")] WorkoutLog workoutLog)
        {
            if (id != workoutLog.Id)
            {
                return NotFound();
            }

            var existingWorkout = await _workoutService.GetByIdAsync(id, GetUserId());
            if (existingWorkout == null)
            {
                return NotFound();
            }

            ModelState.Remove(nameof(WorkoutLog.UserId));
            if (!ModelState.IsValid)
            {
                return View(workoutLog);
            }

            existingWorkout.Date = workoutLog.Date;
            existingWorkout.WorkoutType = workoutLog.WorkoutType;
            existingWorkout.Duration = workoutLog.Duration;
            existingWorkout.Notes = workoutLog.Notes;
            existingWorkout.CaloriesBurned = workoutLog.CaloriesBurned;

            try
            {
                await _workoutService.UpdateAsync(existingWorkout);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _workoutService.ExistsAsync(workoutLog.Id, GetUserId()))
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