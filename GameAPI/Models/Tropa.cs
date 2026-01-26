using System.ComponentModel.DataAnnotations;

namespace GameAPI.Models
{
    public enum TipoTropa
    {
        Triangulo = 1,
        Cuadrado = 2,
        Circulo = 3
    }

    public class Tropa
    {
        public int Id { get; set; }
        
        public TipoTropa Tipo { get; set; }
        
        public int Cantidad { get; set; }
        
        public int CosteBitcoins { get; set; } = 1;
        
        public int NodoPartidaId { get; set; }
        public NodoPartida NodoPartida { get; set; }
        
        public ICollection<MovimientoTropa> Movimientos { get; set; } = new List<MovimientoTropa>();
    }
}