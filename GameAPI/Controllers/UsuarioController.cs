using Microsoft.AspNetCore.Mvc;
using GameAPI.Services;
using GameAPI.Models;
using GameAPI.DTOs;

namespace GameAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;

        public UsuarioController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpPost("registro")]
        public async Task<ActionResult<Usuario>> Registro([FromBody] RegistroRequest request)
        {
            var usuario = await _usuarioService.RegistrarUsuarioAsync(request.NombreUsuario, request.Email, request.Password);
            return Ok(usuario);
        }

        [HttpPost("login")]
        public async Task<ActionResult<Usuario>> Login([FromBody] LoginRequest request)
        {
            var usuario = await _usuarioService.LoginAsync(request.Email, request.Password);
            if (usuario == null)
                return Unauthorized();
            return Ok(usuario);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Usuario>> ObtenerUsuario(int id)
        {
            var usuario = await _usuarioService.ObtenerUsuarioAsync(id);
            if (usuario == null)
                return NotFound();
            return Ok(usuario);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<bool>> ActualizarUsuario(int id, [FromBody] ActualizarUsuarioRequest request)
        {
            var resultado = await _usuarioService.ActualizarUsuarioAsync(id, request.NombreUsuario, request.Email);
            return Ok(resultado);
        }

        [HttpGet("{id}/partidas")]
        public async Task<ActionResult<List<Partida>>> ObtenerPartidasUsuario(int id)
        {
            var partidas = await _usuarioService.ObtenerPartidasUsuarioAsync(id);
            return Ok(partidas);
        }
    }
}