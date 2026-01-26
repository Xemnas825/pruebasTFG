using Microsoft.EntityFrameworkCore;
using GameAPI.Models;

namespace GameAPI.Data
{
    public class GameDbContext : DbContext
    {
        public GameDbContext(DbContextOptions<GameDbContext> options) : base(options) { }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Tier> Tiers { get; set; }
        public DbSet<Partida> Partidas { get; set; }
        public DbSet<Mapa> Mapas { get; set; }
        public DbSet<Nodo> Nodos { get; set; }
        public DbSet<Tropa> Tropas { get; set; }
        public DbSet<PartidaJugador> PartidaJugadores { get; set; }
        public DbSet<NodoPartida> NodoPartidas { get; set; }
        public DbSet<MovimientoTropa> MovimientoTropas { get; set; }
        public DbSet<Combate> Combates { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Usuario - Tier
            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.Tier)
                .WithMany(t => t.Usuarios)
                .HasForeignKey(u => u.TierId);

            // Partida - Ganador
            modelBuilder.Entity<Partida>()
                .HasOne(p => p.Ganador)
                .WithMany()
                .HasForeignKey(p => p.GanadorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Partida - Mapa
            modelBuilder.Entity<Partida>()
                .HasOne(p => p.Mapa)
                .WithMany(m => m.Partidas)
                .HasForeignKey(p => p.MapaId);

            // Nodo - Mapa
            modelBuilder.Entity<Nodo>()
                .HasOne(n => n.Mapa)
                .WithMany(m => m.Nodos)
                .HasForeignKey(n => n.MapaId);

            // PartidaJugador - Partida
            modelBuilder.Entity<PartidaJugador>()
                .HasOne(pj => pj.Partida)
                .WithMany(p => p.Jugadores)
                .HasForeignKey(pj => pj.PartidaId);

            // PartidaJugador - Usuario
            modelBuilder.Entity<PartidaJugador>()
                .HasOne(pj => pj.Usuario)
                .WithMany(u => u.Partidas)
                .HasForeignKey(pj => pj.UsuarioId);

            // PartidaJugador - NodoBase
            modelBuilder.Entity<PartidaJugador>()
                .HasOne(pj => pj.NodoBase)
                .WithMany(np => np.JugadoresBase)
                .HasForeignKey(pj => pj.NodoBaseId)
                .OnDelete(DeleteBehavior.Restrict);

            // NodoPartida - Partida
            modelBuilder.Entity<NodoPartida>()
                .HasOne(np => np.Partida)
                .WithMany(p => p.NodosPartida)
                .HasForeignKey(np => np.PartidaId);

            // NodoPartida - Nodo
            modelBuilder.Entity<NodoPartida>()
                .HasOne(np => np.Nodo)
                .WithMany(n => n.NodosPartida)
                .HasForeignKey(np => np.NodoId);

            // NodoPartida - Controlador
            modelBuilder.Entity<NodoPartida>()
                .HasOne(np => np.Controlador)
                .WithMany()
                .HasForeignKey(np => np.ControladorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Tropa - NodoPartida
            modelBuilder.Entity<Tropa>()
                .HasOne(t => t.NodoPartida)
                .WithMany(np => np.Tropas)
                .HasForeignKey(t => t.NodoPartidaId);

            // MovimientoTropa - Partida
            modelBuilder.Entity<MovimientoTropa>()
                .HasOne(mt => mt.Partida)
                .WithMany(p => p.Movimientos)
                .HasForeignKey(mt => mt.PartidaId);

            // MovimientoTropa - Nodos
            modelBuilder.Entity<MovimientoTropa>()
                .HasOne(mt => mt.NodoOrigen)
                .WithMany(n => n.MovimientosOrigen)
                .HasForeignKey(mt => mt.NodoOrigenId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MovimientoTropa>()
                .HasOne(mt => mt.NodoDestino)
                .WithMany(n => n.MovimientosDestino)
                .HasForeignKey(mt => mt.NodoDestinoId)
                .OnDelete(DeleteBehavior.Restrict);

            // MovimientoTropa - Tropa
            modelBuilder.Entity<MovimientoTropa>()
                .HasOne(mt => mt.Tropa)
                .WithMany(t => t.Movimientos)
                .HasForeignKey(mt => mt.TropaId);

            // MovimientoTropa - Combate
            modelBuilder.Entity<MovimientoTropa>()
                .HasOne(mt => mt.Combate)
                .WithMany(c => c.Movimientos)
                .HasForeignKey(mt => mt.CombateId)
                .OnDelete(DeleteBehavior.Restrict);

            // Combate - Partida
            modelBuilder.Entity<Combate>()
                .HasOne(c => c.Partida)
                .WithMany(p => p.Combates)
                .HasForeignKey(c => c.PartidaId);

            // Combate - NodoPartida
            modelBuilder.Entity<Combate>()
                .HasOne(c => c.NodoPartida)
                .WithMany()
                .HasForeignKey(c => c.NodoPartidaId);

            // Combate - Atacante
            modelBuilder.Entity<Combate>()
                .HasOne(c => c.Atacante)
                .WithMany()
                .HasForeignKey(c => c.AtacanteId)
                .OnDelete(DeleteBehavior.Restrict);

            // Combate - Defensor
            modelBuilder.Entity<Combate>()
                .HasOne(c => c.Defensor)
                .WithMany()
                .HasForeignKey(c => c.DefensorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Combate - Ganador
            modelBuilder.Entity<Combate>()
                .HasOne(c => c.Ganador)
                .WithMany()
                .HasForeignKey(c => c.GanadorId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}