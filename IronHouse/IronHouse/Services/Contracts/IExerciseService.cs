using IronHouse.Helpers;
using IronHouse.Models;

namespace IronHouse.Services.Contracts
{
    public interface IExerciseService
    {
        Task<IEnumerable<Exercise>> GetAllAsync();
        Task<PaginatedList<Exercise>> GetPaginatedAsync(string? searchTerm, string? muscleGroup, int pageIndex, int pageSize);
        Task<IEnumerable<string>> GetMuscleGroupsAsync();
        Task<Exercise?> GetByIdAsync(int id);
        Task CreateAsync(Exercise exercise);
        Task UpdateAsync(Exercise exercise);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}