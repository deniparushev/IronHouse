using IronHouse.Models;
using IronHouse.Services.Contracts;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IronHouse.Areas.Admin.Controllers
{
    public class DashboardController : AdminBaseController
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IExerciseService _exerciseService;

        public DashboardController(
            UserManager<ApplicationUser> userManager,
            IExerciseService exerciseService)
        {
            _userManager = userManager;
            _exerciseService = exerciseService;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalUsers = await _userManager.Users.CountAsync();
            ViewBag.TotalExercises = (await _exerciseService.GetAllAsync()).Count();
            return View();
        }
    }
}