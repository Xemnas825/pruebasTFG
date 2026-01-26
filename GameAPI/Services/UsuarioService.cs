using Microsoft.EntityFrameworkCore;
using GameAPI.Data;
using GameAPI.Models;

namespace GameAPI.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly GameDbContext _context;

        public UsuarioService(GameDbContext context)
        {
            _context = context;
        }

        public async Task<Usuario> RegistrarUsuarioAsync(string nombreUsuario, string email, string password)
        {
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(password);
            
            var usuario = new Usuario
            {
                NombreUsuario = nombreUsuario,
                Email = email,
                PasswordHash = passwordHash,
                TierId = 1 // Tier Bronce por defecto
            };

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();
            return usuario;
        }

        public async Task<Usuario?> LoginAsync(string email, string password)
        {
            var usuario = await _context.Usuarios
                .Include(u => u.Tier)
                .FirstOrDefaultAsync(u => u.Email == email);

            if (usuario == null || !BCrypt.Net.BCrypt.Verify(password, usuario.PasswordHash))
                return null;

            return usuario;
        }

        public async Task<Usuario?> ObtenerUsuarioAsync(int id)
        {
            return await _context.Usuarios
                .Include(u => u.Tier)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<bool> ActualizarTierAsync(int usuarioId, int tierId)
        {
            var usuario = await _context.Usuarios.FindAsync(usuarioId);
            if (usuario == null)
                return false;

            usuario.TierId = tierId;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ActualizarUsuarioAsync(int id, string nombreUsuario, string email)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
                return false;

            usuario.NombreUsuario = nombreUsuario;
            usuario.Email = email;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Partida>> ObtenerPartidasUsuarioAsync(int usuarioId)
        {
            return await _context.PartidaJugadores
                .Where(pj => pj.UsuarioId == usuarioId)
                .Include(pj => pj.Partida)
                .Select(pj => pj.Partida)
                .ToListAsync();
        }
    }
}