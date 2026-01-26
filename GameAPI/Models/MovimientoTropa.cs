namespace GameAPI.Models
{
    public enum EstadoMovimiento
    {
        EnTransito,
        Completado,
        Cancelado
    }

    public class MovimientoTropa
    {
        public int Id { get; set; }
        
        public int PartidaId { get; set; }
        public Partida Partida { get; set; }
        
        public int NodoOrigenId { get; set; }
        public Nodo NodoOrigen { get; set; }
        
        public int NodoDestinoId { get; set; }
        public Nodo NodoDestino { get; set; }
        
        public int TropaId { get; set; }
        public Tropa Tropa { get; set; }
        
        public DateTime FechaInicio { get; set; } = DateTime.UtcNow;
        public DateTime FechaLlegada { get; set; }
        
        public EstadoMovimiento Estado { get; set; } = EstadoMovimiento.EnTransito;
        
        public int? CombateId { get; set; }
        public Combate? Combate { get; set; }
    }
}