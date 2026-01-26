using GameAPI.Models;

namespace GameAPI.Services
{
    public interface ICombateService
    {
        Task<Combate> ResolverCombateAsync(int partidaId, int nodoPartidaId, List<Tropa> tropasAtacantes, List<Tropa> tropasDefensoras);
        Task<List<Combate>> ObtenerCombatesPartidaAsync(int partidaId);
        Task<Combate?> ObtenerCombateAsync(int combateId);
        bool CalcularVentaja(TipoTropa atacante, TipoTropa defensor);
        int CalcularDaño(List<Tropa> tropasAtacantes, List<Tropa> tropasDefensoras);
    }
}