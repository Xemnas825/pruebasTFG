using System.ComponentModel.DataAnnotations;

namespace GameAPI.Models
{
    public class Mapa
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Nombre { get; set; }
        
        public int Ancho { get; set; }
        public int Alto { get; set; }
        
        public ICollection<Nodo> Nodos { get; set; } = new List<Nodo>();
        public ICollection<Partida> Partidas { get; set; } = new List<Partida>();
    }
}