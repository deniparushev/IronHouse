using IronHouse.Helpers;
using IronHouse.Models;

namespace IronHouse.Services.Contracts
{
    public interface IWorkoutService
    {
        Task<IEnumerable<WorkoutLog>> GetAllByUserIdAsync(string userId);
        Task<PaginatedList<WorkoutLog>> GetPaginatedByUserIdAsync(string userId, string? searchTerm, int pageIndex, int pageSize);
        Task<WorkoutLog?> GetByIdAsync(int id, string userId);
        Task<WorkoutLog?> GetByIdWithSetsAsync(int id, string userId);
        Task CreateAsync(WorkoutLog workoutLog);
        Task UpdateAsync(WorkoutLog workoutLog);
        Task DeleteAsync(int id, string userId);
        Task<bool> ExistsAsync(int id, string userId);
    }
}