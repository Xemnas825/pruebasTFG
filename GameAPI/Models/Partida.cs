using System.ComponentModel.DataAnnotations;

namespace GameAPI.Models
{
    public enum EstadoPartida
    {
        Esperando,
        EnCurso,
        Finalizada
    }

    public class Partida
    {
        public int Id { get; set; }
        
        public DateTime FechaInicio { get; set; } = DateTime.UtcNow;
        public DateTime? FechaFin { get; set; }
        
        public EstadoPartida Estado { get; set; } = EstadoPartida.Esperando;
        
        public int? GanadorId { get; set; }
        public Usuario? Ganador { get; set; }
        
        public int MapaId { get; set; }
        public Mapa Mapa { get; set; }
        
        public ICollection<PartidaJugador> Jugadores { get; set; } = new List<PartidaJugador>();
        public ICollection<NodoPartida> NodosPartida { get; set; } = new List<NodoPartida>();
        public ICollection<MovimientoTropa> Movimientos { get; set; } = new List<MovimientoTropa>();
        public ICollection<Combate> Combates { get; set; } = new List<Combate>();
    }
}