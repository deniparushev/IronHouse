using System.Security.Claims;
using IronHouse.Models;
using IronHouse.Services.Contracts;
using IronHouse.ViewModels;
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
            return View(new BodyMeasurementFormViewModel { Date = DateTime.Today });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BodyMeasurementFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var measurement = new BodyMeasurement
            {
                UserId = GetUserId(),
                Date = model.Date,
                WeightKg = model.WeightKg,
                BodyFatPercentage = model.BodyFatPercentage,
                ChestCm = model.ChestCm,
                WaistCm = model.WaistCm,
                ArmsCm = model.ArmsCm,
                Notes = model.Notes
            };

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

            var model = new BodyMeasurementFormViewModel
            {
                Id = measurement.Id,
                Date = measurement.Date,
                WeightKg = measurement.WeightKg,
                BodyFatPercentage = measurement.BodyFatPercentage,
                ChestCm = measurement.ChestCm,
                WaistCm = measurement.WaistCm,
                ArmsCm = measurement.ArmsCm,
                Notes = measurement.Notes
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, BodyMeasurementFormViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var measurement = await _bodyMeasurementService.GetByIdAsync(id, GetUserId());
            if (measurement == null)
            {
                return NotFound();
            }

            measurement.Date = model.Date;
            measurement.WeightKg = model.WeightKg;
            measurement.BodyFatPercentage = model.BodyFatPercentage;
            measurement.ChestCm = model.ChestCm;
            measurement.WaistCm = model.WaistCm;
            measurement.ArmsCm = model.ArmsCm;
            measurement.Notes = model.Notes;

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