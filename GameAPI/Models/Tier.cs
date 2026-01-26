using System.ComponentModel.DataAnnotations;

namespace GameAPI.Models
{
    public class Tier
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(30)]
        public string Nombre { get; set; }
        
        public int PuntosMinimos { get; set; }
        public int PuntosMaximos { get; set; }
        
        public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
    }
}