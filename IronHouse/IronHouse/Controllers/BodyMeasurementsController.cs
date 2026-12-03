using System.Security.Claims;
using IronHouse.Models;
using IronHouse.Services.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IronHouse.Controllers
{
    [Authorize]
    public class BodyMeasurementsController : Controller
    {
        private readonly IBodyMeasurementService _bodyMeasurementService;

        public BodyMeasurementsController(IBodyMeasurementService bodyMeasurementService)
        {
            _bodyMeasurementService = bodyMeasurementService;
        }

        private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        public async Task<IActionResult> Index()
        {
            var measurements = await _bodyMeasurementService.GetAllByUserIdAsync(GetUserId());
            return View(measurements);
        }

        public IActionResult Create()
        {
            return View(new BodyMeasurement { Date = DateTime.Today });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Date,WeightKg,BodyFatPercentage,ChestCm,WaistCm,ArmsCm,Notes")] BodyMeasurement measurement)
        {
            measurement.UserId = GetUserId();
            ModelState.Remove(nameof(BodyMeasurement.UserId));

            if (!ModelState.IsValid)
            {
                return View(measurement);
            }

            await _bodyMeasurementService.CreateAsync(measurement);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var measurement = await _bodyMeasurementService.GetByIdAsync(id.Value, GetUserId());
            if (measurement == null)
            {
                return NotFound();
            }

            return View(measurement);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Date,WeightKg,BodyFatPercentage,ChestCm,WaistCm,ArmsCm,Notes")] BodyMeasurement measurement)
        {
            if (id != measurement.Id)
            {
                return NotFound();
            }

            var userId = GetUserId();
            if (!await _bodyMeasurementService.ExistsAsync(id, userId))
            {
                return NotFound();
            }

            measurement.UserId = userId;
            ModelState.Remove(nameof(BodyMeasurement.UserId));

            if (!ModelState.IsValid)
            {
                return View(measurement);
            }

            await _bodyMeasurementService.UpdateAsync(measurement);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var measurement = await _bodyMeasurementService.GetByIdAsync(id.Value, GetUserId());
            if (measurement == null)
            {
                return NotFound();
            }

            return View(measurement);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _bodyMeasurementService.DeleteAsync(id, GetUserId());
            return RedirectToAction(nameof(Index));
        }
    }
}