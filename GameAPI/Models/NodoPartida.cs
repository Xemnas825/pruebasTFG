namespace GameAPI.Models
{
    public class NodoPartida
    {
        public int Id { get; set; }
        
        public int PartidaId { get; set; }
        public Partida Partida { get; set; }
        
        public int NodoId { get; set; }
        public Nodo Nodo { get; set; }
        
        public int? ControladorId { get; set; }
        public PartidaJugador? Controlador { get; set; }
        
        public DateTime? FechaConquista { get; set; }
        
        public ICollection<Tropa> Tropas { get; set; } = new List<Tropa>();
        public ICollection<PartidaJugador> JugadoresBase { get; set; } = new List<PartidaJugador>();
    }
}