using IronHouse.Data;
using IronHouse.Helpers;
using IronHouse.Models;
using IronHouse.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace IronHouse.Services
{
    public class WorkoutService : IWorkoutService
    {
        private readonly ApplicationDbContext _context;

        public WorkoutService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<WorkoutLog>> GetAllByUserIdAsync(string userId)
        {
            return await _context.WorkoutLogs
                .AsNoTracking()
                .Where(w => w.UserId == userId)
                .Include(w => w.SetLogs)
                    .ThenInclude(s => s.Exercise)
                .OrderByDescending(w => w.Date)
                .ToListAsync();
        }

        public async Task<PaginatedList<WorkoutLog>> GetPaginatedByUserIdAsync(string userId, string? searchTerm, int pageIndex, int pageSize)
        {
            var query = _context.WorkoutLogs
                .AsNoTracking()
                .Where(w => w.UserId == userId)
                .Include(w => w.SetLogs)
                    .ThenInclude(s => s.Exercise)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var normalizedSearch = searchTerm.Trim().ToLower();
                query = query.Where(w =>
                    w.WorkoutType.ToLower().Contains(normalizedSearch) ||
                    (w.Notes != null && w.Notes.ToLower().Contains(normalizedSearch)));
            }

            query = query
                .OrderByDescending(w => w.Date)
                .ThenByDescending(w => w.Id);

            return await PaginatedList<WorkoutLog>.CreateAsync(query, pageIndex, pageSize);
        }

        public async Task<WorkoutLog?> GetByIdAsync(int id, string userId)
        {
            return await _context.WorkoutLogs
                .FirstOrDefaultAsync(w => w.Id == id && w.UserId == userId);
        }

        public async Task<WorkoutLog?> GetByIdWithSetsAsync(int id, string userId)
        {
            return await _context.WorkoutLogs
                .Include(w => w.SetLogs)
                    .ThenInclude(s => s.Exercise)
                .FirstOrDefaultAsync(w => w.Id == id && w.UserId == userId);
        }

        public async Task CreateAsync(WorkoutLog workoutLog)
        {
            await _context.WorkoutLogs.AddAsync(workoutLog);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(WorkoutLog workoutLog)
        {
            _context.WorkoutLogs.Update(workoutLog);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id, string userId)
        {
            var workoutLog = await _context.WorkoutLogs
                .FirstOrDefaultAsync(w => w.Id == id && w.UserId == userId);

            if (workoutLog != null)
            {
                _context.WorkoutLogs.Remove(workoutLog);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id, string userId)
        {
            return await _context.WorkoutLogs.AnyAsync(w => w.Id == id && w.UserId == userId);
        }
    }
}