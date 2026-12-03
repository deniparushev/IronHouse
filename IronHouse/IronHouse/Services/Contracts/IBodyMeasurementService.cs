using IronHouse.Models;

namespace IronHouse.Services.Contracts
{
    public interface IBodyMeasurementService
    {
            Task<IEnumerable<BodyMeasurement>> GetAllByUserIdAsync(string userId);
            Task<BodyMeasurement?> GetByIdAsync(int id, string userId);
            Task CreateAsync(BodyMeasurement measurement);
            Task UpdateAsync(BodyMeasurement measurement);
            Task DeleteAsync(int id, string userId);
            Task<bool> ExistsAsync(int id, string userId);
    }
}

