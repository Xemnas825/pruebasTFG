namespace GameAPI.DTOs
{
    public class CrearPartidaRequest
    {
        public int UsuarioId { get; set; }
        public int MapaId { get; set; }
    }

    public class UnirsePartidaRequest
    {
        public int UsuarioId { get; set; }
    }

    public class FinalizarPartidaRequest
    {
        public int GanadorId { get; set; }
    }

    public class BuscarPartidaRequest
    {
        public int UsuarioId { get; set; }
        public int MapaId { get; set; }
    }
}