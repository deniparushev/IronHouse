using IronHouse.Data;
using IronHouse.Models;
using IronHouse.Services;
using Microsoft.EntityFrameworkCore;

namespace IronHouse.Tests
{
    [TestFixture]
    public class WorkoutServiceTests
    {
        private ApplicationDbContext _context = null!;
        private WorkoutService _service = null!;

        [SetUp]
        public void SetUp()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);
            _service = new WorkoutService(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        [Test]
        public async Task CreateAsync_AddsWorkoutLogToDatabase()
        {
            var workout = new WorkoutLog
            {
                UserId = "user-1",
                Date = new DateTime(2026, 12, 6),
                WorkoutType = "Push Day",
                Duration = 65,
                CaloriesBurned = 420,
                Notes = "Strong bench session"
            };

            await _service.CreateAsync(workout);

            var count = await _context.WorkoutLogs.CountAsync();
            Assert.That(count, Is.EqualTo(1));
        }

        [Test]
        public async Task GetAllByUserIdAsync_ReturnsOnlyUserWorkoutsOrderedByDateDescending()
        {
            await _context.WorkoutLogs.AddRangeAsync(
                new WorkoutLog { UserId = "user-1", Date = new DateTime(2026, 12, 1), WorkoutType = "Legs", Duration = 60 },
                new WorkoutLog { UserId = "user-1", Date = new DateTime(2026, 12, 5), WorkoutType = "Pull", Duration = 55 },
                new WorkoutLog { UserId = "user-2", Date = new DateTime(2026, 12, 6), WorkoutType = "Full Body", Duration = 70 }
            );
            await _context.SaveChangesAsync();

            var result = (await _service.GetAllByUserIdAsync("user-1")).ToList();

            Assert.That(result.Count, Is.EqualTo(2));
            Assert.That(result[0].WorkoutType, Is.EqualTo("Pull"));
            Assert.That(result[1].WorkoutType, Is.EqualTo("Legs"));
        }

        [Test]
        public async Task GetPaginatedByUserIdAsync_FiltersBySearchTermAndPaginates()
        {
            await _context.WorkoutLogs.AddRangeAsync(
                new WorkoutLog { UserId = "user-1", Date = new DateTime(2026, 12, 1), WorkoutType = "Push Day", Duration = 60, Notes = "Chest focus" },
                new WorkoutLog { UserId = "user-1", Date = new DateTime(2026, 12, 2), WorkoutType = "Push Hypertrophy", Duration = 50, Notes = "Shoulders" },
                new WorkoutLog { UserId = "user-1", Date = new DateTime(2026, 12, 3), WorkoutType = "Leg Day", Duration = 75, Notes = "Heavy squats" },
                new WorkoutLog { UserId = "user-2", Date = new DateTime(2026, 12, 4), WorkoutType = "Push Day", Duration = 60 }
            );
            await _context.SaveChangesAsync();

            var page1 = await _service.GetPaginatedByUserIdAsync("user-1", "push", pageIndex: 1, pageSize: 1);

            Assert.That(page1.Count, Is.EqualTo(1));
            Assert.That(page1.TotalPages, Is.EqualTo(2));
            Assert.That(page1.HasNextPage, Is.True);
            Assert.That(page1[0].WorkoutType, Is.EqualTo("Push Hypertrophy"));
        }

        [Test]
        public async Task GetByIdAsync_ReturnsWorkoutOnlyForOwner()
        {
            var workout = new WorkoutLog { UserId = "user-1", Date = DateTime.Today, WorkoutType = "Upper", Duration = 50 };
            await _context.WorkoutLogs.AddAsync(workout);
            await _context.SaveChangesAsync();

            var own = await _service.GetByIdAsync(workout.Id, "user-1");
            var other = await _service.GetByIdAsync(workout.Id, "user-2");

            Assert.That(own, Is.Not.Null);
            Assert.That(other, Is.Null);
        }

        [Test]
        public async Task GetByIdWithSetsAsync_IncludesSetLogsAndExercises()
        {
            var exercise = new Exercise { Name = "Deadlift", MuscleGroup = "Back" };
            await _context.Exercises.AddAsync(exercise);
            await _context.SaveChangesAsync();

            var workout = new WorkoutLog
            {
                UserId = "user-1",
                Date = DateTime.Today,
                WorkoutType = "Pull Day",
                Duration = 60,
                SetLogs = new List<SetLog>
                {
                    new SetLog { ExerciseId = exercise.Id, WeightKg = 140, Reps = 5 }
                }
            };
            await _context.WorkoutLogs.AddAsync(workout);
            await _context.SaveChangesAsync();

            var result = await _service.GetByIdWithSetsAsync(workout.Id, "user-1");

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.SetLogs.Count, Is.EqualTo(1));
            Assert.That(result.SetLogs.First().Exercise!.Name, Is.EqualTo("Deadlift"));
        }

        [Test]
        public async Task UpdateAsync_ModifiesExistingWorkoutLog()
        {
            var workout = new WorkoutLog { UserId = "user-1", Date = DateTime.Today, WorkoutType = "Cardio", Duration = 30 };
            await _context.WorkoutLogs.AddAsync(workout);
            await _context.SaveChangesAsync();

            workout.Duration = 45;
            workout.Notes = "Added incline walk";
            await _service.UpdateAsync(workout);

            var updated = await _service.GetByIdAsync(workout.Id, "user-1");
            Assert.That(updated!.Duration, Is.EqualTo(45));
            Assert.That(updated.Notes, Is.EqualTo("Added incline walk"));
        }

        [Test]
        public async Task DeleteAsync_DeletesOnlyOwnedWorkoutLog()
        {
            var workout = new WorkoutLog { UserId = "user-1", Date = DateTime.Today, WorkoutType = "Arms", Duration = 40 };
            await _context.WorkoutLogs.AddAsync(workout);
            await _context.SaveChangesAsync();

            await _service.DeleteAsync(workout.Id, "user-2");
            Assert.That(await _service.ExistsAsync(workout.Id, "user-1"), Is.True);

            await _service.DeleteAsync(workout.Id, "user-1");
            Assert.That(await _service.ExistsAsync(workout.Id, "user-1"), Is.False);
        }
    }
}