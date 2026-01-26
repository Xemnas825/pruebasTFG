using System.ComponentModel.DataAnnotations;

namespace GameAPI.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(50)]
        public string NombreUsuario { get; set; }
        
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        
        [Required]
        public string PasswordHash { get; set; }
        
        public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
        
        public int TierId { get; set; }
        public Tier Tier { get; set; }
        
        public ICollection<PartidaJugador> Partidas { get; set; } = new List<PartidaJugador>();
    }
}