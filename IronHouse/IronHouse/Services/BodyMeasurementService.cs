using IronHouse.Data;
using IronHouse.Models;
using IronHouse.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace IronHouse.Services
{
    public class BodyMeasurementService : IBodyMeasurementService
    {
        private readonly ApplicationDbContext _context;

        public BodyMeasurementService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BodyMeasurement>> GetAllByUserIdAsync(string userId)
        {
            return await _context.BodyMeasurements
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.Date)
                .ThenByDescending(b => b.Id)
                .ToListAsync();
        }

        public async Task<BodyMeasurement?> GetByIdAsync(int id, string userId)
        {
            return await _context.BodyMeasurements
                .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);
        }

        public async Task CreateAsync(BodyMeasurement measurement)
        {
            await _context.BodyMeasurements.AddAsync(measurement);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(BodyMeasurement measurement)
        {
            _context.BodyMeasurements.Update(measurement);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id, string userId)
        {
            var measurement = await GetByIdAsync(id, userId);
            if (measurement != null)
            {
                _context.BodyMeasurements.Remove(measurement);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id, string userId)
        {
            return await _context.BodyMeasurements
                .AnyAsync(b => b.Id == id && b.UserId == userId);
        }
    }
}