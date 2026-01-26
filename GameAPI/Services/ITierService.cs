using GameAPI.Models;

namespace GameAPI.Services
{
    public interface ITierService
    {
        Task<List<Tier>> ObtenerTiersAsync();
        Task<Tier?> ObtenerTierAsync(int id);
    }
}