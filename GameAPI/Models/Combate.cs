namespace GameAPI.Models
{
    public class Combate
    {
        public int Id { get; set; }
        
        public int PartidaId { get; set; }
        public Partida Partida { get; set; }
        
        public int NodoPartidaId { get; set; }
        public NodoPartida NodoPartida { get; set; }
        
        public int AtacanteId { get; set; }
        public PartidaJugador Atacante { get; set; }
        
        public int? DefensorId { get; set; }
        public PartidaJugador? Defensor { get; set; }
        
        public string TropasAtacantes { get; set; } // JSON con tipos y cantidades
        public string TropasDefensoras { get; set; } // JSON con tipos y cantidades
        
        public int? GanadorId { get; set; }
        public PartidaJugador? Ganador { get; set; }
        
        public string ResultadoCombate { get; set; } // JSON con detalles del resultado
        
        public DateTime FechaCombate { get; set; } = DateTime.UtcNow;
        
        public ICollection<MovimientoTropa> Movimientos { get; set; } = new List<MovimientoTropa>();
    }
}