using IronHouse.Data;
using IronHouse.Helpers;
using IronHouse.Models;
using IronHouse.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace IronHouse.Services
{
    public class ExerciseService : IExerciseService
    {
        private readonly ApplicationDbContext _context;

        public ExerciseService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Exercise>> GetAllAsync()
        {
            return await _context.Exercises
                .AsNoTracking()
                .OrderBy(e => e.MuscleGroup)
                .ThenBy(e => e.Name)
                .ToListAsync();
        }

        public async Task<PaginatedList<Exercise>> GetPaginatedAsync(string? searchTerm, string? muscleGroup, int pageIndex, int pageSize)
        {
            var query = _context.Exercises.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var normalizedSearch = searchTerm.Trim().ToLower();
                query = query.Where(e =>
                    e.Name.ToLower().Contains(normalizedSearch) ||
                    (e.Description != null && e.Description.ToLower().Contains(normalizedSearch)));
            }

            if (!string.IsNullOrWhiteSpace(muscleGroup))
            {
                query = query.Where(e => e.MuscleGroup == muscleGroup);
            }

            query = query
                .OrderBy(e => e.MuscleGroup)
                .ThenBy(e => e.Name);

            return await PaginatedList<Exercise>.CreateAsync(query, pageIndex, pageSize);
        }

        public async Task<IEnumerable<string>> GetMuscleGroupsAsync()
        {
            return await _context.Exercises
                .AsNoTracking()
                .Select(e => e.MuscleGroup)
                .Distinct()
                .OrderBy(mg => mg)
                .ToListAsync();
        }

        public async Task<Exercise?> GetByIdAsync(int id)
        {
            return await _context.Exercises
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task CreateAsync(Exercise exercise)
        {
            await _context.Exercises.AddAsync(exercise);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Exercise exercise)
        {
            _context.Exercises.Update(exercise);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var exercise = await _context.Exercises.FirstOrDefaultAsync(e => e.Id == id);
            if (exercise != null)
            {
                _context.Exercises.Remove(exercise);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Exercises.AnyAsync(e => e.Id == id);
        }
    }
}