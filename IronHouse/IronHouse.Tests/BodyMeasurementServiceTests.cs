using IronHouse.Data;
using IronHouse.Models;
using IronHouse.Services;
using Microsoft.EntityFrameworkCore;

namespace IronHouse.Tests
{
    [TestFixture]
    public class BodyMeasurementServiceTests
    {
        private ApplicationDbContext _context = null!;
        private BodyMeasurementService _service = null!;

        [SetUp]
        public void SetUp()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);
            _service = new BodyMeasurementService(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        [Test]
        public async Task GetAllByUserIdAsync_IsolatesUserMeasurements_OrderedByDateDescending()
        {
            await _context.BodyMeasurements.AddRangeAsync(
                new BodyMeasurement { UserId = "user-1", Date = new DateTime(2026, 12, 1), WeightKg = 80.5 },
                new BodyMeasurement { UserId = "user-1", Date = new DateTime(2026, 12, 5), WeightKg = 81.0 },
                new BodyMeasurement { UserId = "user-2", Date = new DateTime(2026, 12, 6), WeightKg = 92.0 }
            );
            await _context.SaveChangesAsync();

            var result = (await _service.GetAllByUserIdAsync("user-1")).ToList();

            Assert.That(result.Count, Is.EqualTo(2));
            Assert.That(result[0].WeightKg, Is.EqualTo(81.0));
            Assert.That(result[1].WeightKg, Is.EqualTo(80.5));
        }

        [Test]
        public async Task GetByIdAsync_ReturnsNull_WhenMeasurementBelongsToAnotherUser()
        {
            var measurement = new BodyMeasurement { UserId = "user-1", Date = DateTime.Today, WeightKg = 78.0 };
            await _context.BodyMeasurements.AddAsync(measurement);
            await _context.SaveChangesAsync();

            var ownResult = await _service.GetByIdAsync(measurement.Id, "user-1");
            var otherUserResult = await _service.GetByIdAsync(measurement.Id, "user-2");

            Assert.That(ownResult, Is.Not.Null);
            Assert.That(otherUserResult, Is.Null);
        }

        [Test]
        public async Task CreateAndUpdateAsync_PersistsChanges()
        {
            var measurement = new BodyMeasurement { UserId = "user-1", Date = DateTime.Today, WeightKg = 82.0 };
            await _service.CreateAsync(measurement);

            measurement.WeightKg = 81.2;
            measurement.WaistCm = 80.0;
            await _service.UpdateAsync(measurement);

            var updated = await _service.GetByIdAsync(measurement.Id, "user-1");
            Assert.That(updated!.WeightKg, Is.EqualTo(81.2));
            Assert.That(updated.WaistCm, Is.EqualTo(80.0));
        }

        [Test]
        public async Task DeleteAsync_OnlyDeletesOwnedMeasurement()
        {
            var measurement = new BodyMeasurement { UserId = "user-1", Date = DateTime.Today, WeightKg = 85.0 };
            await _context.BodyMeasurements.AddAsync(measurement);
            await _context.SaveChangesAsync();

            await _service.DeleteAsync(measurement.Id, "user-2");
            Assert.That(await _service.ExistsAsync(measurement.Id, "user-1"), Is.True);

            await _service.DeleteAsync(measurement.Id, "user-1");
            Assert.That(await _service.ExistsAsync(measurement.Id, "user-1"), Is.False);
        }
    }
}