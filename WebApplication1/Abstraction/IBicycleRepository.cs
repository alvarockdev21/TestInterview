using WebApplication1.Models;

namespace WebApplication1.Abstraction;

public interface IBicycleRepository
{
    Task<IEnumerable<Bicycle>> GetBicyclesAsync();
    Task<bool> AddBicycleAsync(Bicycle bycicle);
    Task<bool> UpdateBicycleAsync(Bicycle bycicle);

    Task<bool> DeleteBicycleAsync(int id);
}
