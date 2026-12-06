using IronHouse.Data;
using IronHouse.Models;
using IronHouse.Services;
using Microsoft.EntityFrameworkCore;

namespace IronHouse.Tests
{
    [TestFixture]
    public class ExerciseServiceTests
    {
        private ApplicationDbContext _context = null!;
        private ExerciseService _service = null!;

        [SetUp]
        public void SetUp()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);
            _service = new ExerciseService(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        [Test]
        public async Task CreateAsync_AddsExerciseToDatabase()
        {
            var exercise = new Exercise
            {
                Name = "Bench Press",
                MuscleGroup = "Chest",
                Description = "Barbell flat bench press"
            };

            await _service.CreateAsync(exercise);

            var count = await _context.Exercises.CountAsync();
            Assert.That(count, Is.EqualTo(1));
        }

        [Test]
        public async Task GetAllAsync_ReturnsExercisesOrderedByMuscleGroupThenName()
        {
            await _context.Exercises.AddRangeAsync(
                new Exercise { Name = "Squat", MuscleGroup = "Legs" },
                new Exercise { Name = "Incline Press", MuscleGroup = "Chest" },
                new Exercise { Name = "Bench Press", MuscleGroup = "Chest" }
            );
            await _context.SaveChangesAsync();

            var result = (await _service.GetAllAsync()).ToList();

            Assert.That(result.Count, Is.EqualTo(3));
            Assert.That(result[0].Name, Is.EqualTo("Bench Press"));
            Assert.That(result[1].Name, Is.EqualTo("Incline Press"));
            Assert.That(result[2].Name, Is.EqualTo("Squat"));
        }

        [Test]
        public async Task GetPaginatedAsync_FiltersBySearchTermAndMuscleGroup()
        {
            await _context.Exercises.AddRangeAsync(
                new Exercise { Name = "Barbell Bench Press", MuscleGroup = "Chest", Description = "Compound push" },
                new Exercise { Name = "Dumbbell Fly", MuscleGroup = "Chest", Description = "Isolation movement" },
                new Exercise { Name = "Barbell Row", MuscleGroup = "Back", Description = "Compound pull" }
            );
            await _context.SaveChangesAsync();

            var result = await _service.GetPaginatedAsync("barbell", "Chest", pageIndex: 1, pageSize: 5);

            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result[0].Name, Is.EqualTo("Barbell Bench Press"));
            Assert.That(result.TotalPages, Is.EqualTo(1));
        }

        [Test]
        public async Task GetMuscleGroupsAsync_ReturnsDistinctSortedGroups()
        {
            await _context.Exercises.AddRangeAsync(
                new Exercise { Name = "Deadlift", MuscleGroup = "Back" },
                new Exercise { Name = "Pull-Up", MuscleGroup = "Back" },
                new Exercise { Name = "Bicep Curl", MuscleGroup = "Arms" }
            );
            await _context.SaveChangesAsync();

            var groups = (await _service.GetMuscleGroupsAsync()).ToList();

            Assert.That(groups, Is.EqualTo(new[] { "Arms", "Back" }));
        }

        [Test]
        public async Task GetByIdAsync_ReturnsCorrectExercise_OrNullWhenMissing()
        {
            var exercise = new Exercise { Name = "Overhead Press", MuscleGroup = "Shoulders" };
            await _context.Exercises.AddAsync(exercise);
            await _context.SaveChangesAsync();

            var found = await _service.GetByIdAsync(exercise.Id);
            var missing = await _service.GetByIdAsync(999);

            Assert.That(found, Is.Not.Null);
            Assert.That(found!.Name, Is.EqualTo("Overhead Press"));
            Assert.That(missing, Is.Null);
        }

        [Test]
        public async Task UpdateAsync_ModifiesExistingExercise()
        {
            var exercise = new Exercise { Name = "Curl", MuscleGroup = "Arms" };
            await _context.Exercises.AddAsync(exercise);
            await _context.SaveChangesAsync();

            exercise.Name = "Hammer Curl";
            await _service.UpdateAsync(exercise);

            var updated = await _context.Exercises.FindAsync(exercise.Id);
            Assert.That(updated!.Name, Is.EqualTo("Hammer Curl"));
        }

        [Test]
        public async Task DeleteAsync_RemovesExercise_AndExistsAsyncReturnsFalse()
        {
            var exercise = new Exercise { Name = "Plank", MuscleGroup = "Core" };
            await _context.Exercises.AddAsync(exercise);
            await _context.SaveChangesAsync();

            Assert.That(await _service.ExistsAsync(exercise.Id), Is.True);

            await _service.DeleteAsync(exercise.Id);

            Assert.That(await _service.ExistsAsync(exercise.Id), Is.False);
        }
    }
}