using GameAPI.Models;

namespace GameAPI.DTOs
{
    public class CrearTropasRequest
    {
        public int PartidaId { get; set; }
        public int UsuarioId { get; set; }
        public int NodoId { get; set; }
        public TipoTropa TipoTropa { get; set; }
        public int Cantidad { get; set; }
    }

    public class EnviarTropasRequest
    {
        public int PartidaId { get; set; }
        public int UsuarioId { get; set; }
        public int NodoOrigenId { get; set; }
        public int NodoDestinoId { get; set; }
        public TipoTropa TipoTropa { get; set; }
        public int Cantidad { get; set; }
    }
}