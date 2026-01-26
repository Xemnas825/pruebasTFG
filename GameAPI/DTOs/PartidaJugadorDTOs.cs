namespace GameAPI.DTOs
{
    public class ActualizarBitcoinsRequest
    {
        public int Bitcoins { get; set; }
    }

    public class CambiarControladorRequest
    {
        public int? ControladorId { get; set; }
    }
}