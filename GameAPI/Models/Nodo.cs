using System.ComponentModel.DataAnnotations;

namespace GameAPI.Models
{
    public enum TipoNodo
    {
        Base,
        Neutral,
        Conquistable
    }

    public class Nodo
    {
        public int Id { get; set; }
        
        public int PosicionX { get; set; }
        public int PosicionY { get; set; }
        
        public TipoNodo Tipo { get; set; }
        
        public int BitcoinsGenerados { get; set; } = 1;
        
        public int MapaId { get; set; }
        public Mapa Mapa { get; set; }
        
        public ICollection<NodoPartida> NodosPartida { get; set; } = new List<NodoPartida>();
        public ICollection<MovimientoTropa> MovimientosOrigen { get; set; } = new List<MovimientoTropa>();
        public ICollection<MovimientoTropa> MovimientosDestino { get; set; } = new List<MovimientoTropa>();
    }
}