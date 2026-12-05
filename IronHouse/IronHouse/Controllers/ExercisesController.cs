using IronHouse.Models;
using IronHouse.Services.Contracts;
using IronHouse.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IronHouse.Controllers
{
    public class ExercisesController : Controller
    {
        private readonly IExerciseService _exerciseService;

        public ExercisesController(IExerciseService exerciseService)
        {
            _exerciseService = exerciseService;
        }

        public async Task<IActionResult> Index(string? searchTerm, string? muscleGroup, int pageNumber = 1)
        {
            const int pageSize = 6;
            var exercises = await _exerciseService.GetPaginatedAsync(searchTerm, muscleGroup, pageNumber, pageSize);

            ViewData["CurrentSearch"] = searchTerm;
            ViewData["CurrentMuscleGroup"] = muscleGroup;
            ViewData["MuscleGroups"] = await _exerciseService.GetMuscleGroupsAsync();

            return View(exercises);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var exercise = await _exerciseService.GetByIdAsync(id.Value);
            if (exercise == null)
            {
                return NotFound();
            }

            return View(exercise);
        }

        [Authorize(Roles = "Administrator")]
        public IActionResult Create()
        {
            return View(new ExerciseFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Create(ExerciseFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var exercise = new Exercise
            {
                Name = model.Name,
                MuscleGroup = model.MuscleGroup,
                Description = model.Description
            };

            await _exerciseService.CreateAsync(exercise);
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var exercise = await _exerciseService.GetByIdAsync(id.Value);
            if (exercise == null)
            {
                return NotFound();
            }

            var model = new ExerciseFormViewModel
            {
                Id = exercise.Id,
                Name = exercise.Name,
                MuscleGroup = exercise.MuscleGroup,
                Description = exercise.Description
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Edit(int id, ExerciseFormViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var exercise = await _exerciseService.GetByIdAsync(id);
            if (exercise == null)
            {
                return NotFound();
            }

            exercise.Name = model.Name;
            exercise.MuscleGroup = model.MuscleGroup;
            exercise.Description = model.Description;

            try
            {
                await _exerciseService.UpdateAsync(exercise);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _exerciseService.ExistsAsync(model.Id))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var exercise = await _exerciseService.GetByIdAsync(id.Value);
            if (exercise == null)
            {
                return NotFound();
            }

            return View(exercise);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _exerciseService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}