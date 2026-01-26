namespace GameAPI.Models
{
    public enum EstadoJugador
    {
        Activo,
        Eliminado,
        Ganador
    }

    public class PartidaJugador
    {
        public int Id { get; set; }
        
        public int PartidaId { get; set; }
        public Partida Partida { get; set; }
        
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; }
        
        public int Bitcoins { get; set; } = 10;
        
        public EstadoJugador Estado { get; set; } = EstadoJugador.Activo;
        
        public int? NodoBaseId { get; set; }
        public NodoPartida? NodoBase { get; set; }
        
        public DateTime FechaUnion { get; set; } = DateTime.UtcNow;
    }
}