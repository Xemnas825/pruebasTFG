using GameAPI.Models;

namespace GameAPI.Services
{
    public interface IUsuarioService
    {
        Task<Usuario> RegistrarUsuarioAsync(string nombreUsuario, string email, string password);
        Task<Usuario?> LoginAsync(string email, string password);
        Task<Usuario?> ObtenerUsuarioAsync(int id);
        Task<bool> ActualizarTierAsync(int usuarioId, int tierId);
        Task<bool> ActualizarUsuarioAsync(int id, string nombreUsuario, string email);
        Task<List<Partida>> ObtenerPartidasUsuarioAsync(int usuarioId);
    }
}