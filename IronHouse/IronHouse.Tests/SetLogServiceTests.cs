using IronHouse.Data;
using IronHouse.Models;
using IronHouse.Services;
using Microsoft.EntityFrameworkCore;

namespace IronHouse.Tests
{
    [TestFixture]
    public class SetLogServiceTests
    {
        private ApplicationDbContext _context = null!;
        private SetLogService _service = null!;

        [SetUp]
        public void SetUp()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);
            _service = new SetLogService(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        [Test]
        public async Task CreateAsync_AddsSetLogToDatabase()
        {
            var exercise = new Exercise { Name = "Bench Press", MuscleGroup = "Chest" };
            var workout = new WorkoutLog { UserId = "user-1", Date = DateTime.Today, WorkoutType = "Push", Duration = 60 };
            await _context.Exercises.AddAsync(exercise);
            await _context.WorkoutLogs.AddAsync(workout);
            await _context.SaveChangesAsync();

            var setLog = new SetLog
            {
                WorkoutLogId = workout.Id,
                ExerciseId = exercise.Id,
                WeightKg = 80,
                Reps = 8
            };

            await _service.CreateAsync(setLog);

            var count = await _context.SetLogs.CountAsync();
            Assert.That(count, Is.EqualTo(1));
        }

        [Test]
        public async Task GetByIdAsync_ReturnsSetLogWithNavigationProperties_OrNullWhenMissing()
        {
            var exercise = new Exercise { Name = "Squat", MuscleGroup = "Legs" };
            var workout = new WorkoutLog { UserId = "user-1", Date = DateTime.Today, WorkoutType = "Legs", Duration = 70 };
            await _context.Exercises.AddAsync(exercise);
            await _context.WorkoutLogs.AddAsync(workout);
            await _context.SaveChangesAsync();

            var setLog = new SetLog
            {
                WorkoutLogId = workout.Id,
                ExerciseId = exercise.Id,
                WeightKg = 120,
                Reps = 5
            };
            await _context.SetLogs.AddAsync(setLog);
            await _context.SaveChangesAsync();

            var found = await _service.GetByIdAsync(setLog.Id);
            var missing = await _service.GetByIdAsync(999);

            Assert.That(found, Is.Not.Null);
            Assert.That(found!.Exercise, Is.Not.Null);
            Assert.That(found.Exercise!.Name, Is.EqualTo("Squat"));
            Assert.That(found.WorkoutLog, Is.Not.Null);
            Assert.That(found.WorkoutLog!.WorkoutType, Is.EqualTo("Legs"));
            Assert.That(missing, Is.Null);
        }

        [Test]
        public async Task WorkoutBelongsToUserAsync_ReturnsTrueOnlyForOwner()
        {
            var workout = new WorkoutLog { UserId = "user-1", Date = DateTime.Today, WorkoutType = "Pull", Duration = 55 };
            await _context.WorkoutLogs.AddAsync(workout);
            await _context.SaveChangesAsync();

            Assert.That(await _service.WorkoutBelongsToUserAsync(workout.Id, "user-1"), Is.True);
            Assert.That(await _service.WorkoutBelongsToUserAsync(workout.Id, "user-2"), Is.False);
        }

        [Test]
        public async Task WorkoutExistsAsync_ReturnsTrueWhenWorkoutExists_AndFalseOtherwise()
        {
            var workout = new WorkoutLog { UserId = "user-1", Date = DateTime.Today, WorkoutType = "Upper", Duration = 50 };
            await _context.WorkoutLogs.AddAsync(workout);
            await _context.SaveChangesAsync();

            Assert.That(await _service.WorkoutExistsAsync(workout.Id), Is.True);
            Assert.That(await _service.WorkoutExistsAsync(999), Is.False);
        }

        [Test]
        public async Task UpdateAsync_ModifiesWeightAndReps()
        {
            var setLog = new SetLog { WorkoutLogId = 1, ExerciseId = 1, WeightKg = 60, Reps = 10 };
            await _context.SetLogs.AddAsync(setLog);
            await _context.SaveChangesAsync();

            setLog.WeightKg = 65;
            setLog.Reps = 12;
            await _service.UpdateAsync(setLog);

            var updated = await _context.SetLogs.FindAsync(setLog.Id);
            Assert.That(updated!.WeightKg, Is.EqualTo(65));
            Assert.That(updated.Reps, Is.EqualTo(12));
        }

        [Test]
        public async Task DeleteAsync_RemovesSetLog_AndExistsAsyncReturnsFalse()
        {
            var setLog = new SetLog { WorkoutLogId = 1, ExerciseId = 1, WeightKg = 40, Reps = 15 };
            await _context.SetLogs.AddAsync(setLog);
            await _context.SaveChangesAsync();

            Assert.That(await _service.ExistsAsync(setLog.Id), Is.True);

            await _service.DeleteAsync(setLog.Id);

            Assert.That(await _service.ExistsAsync(setLog.Id), Is.False);
        }
    }
}