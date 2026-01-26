using GameAPI.Data;
using GameAPI.Models;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace GameAPI.Services
{
    public class CombateService : ICombateService
    {
        private readonly GameDbContext _context;

        public CombateService(GameDbContext context)
        {
            _context = context;
        }

        public async Task<Combate> ResolverCombateAsync(int partidaId, int nodoPartidaId, List<Tropa> tropasAtacantes, List<Tropa> tropasDefensoras)
        {
            var combate = new Combate
            {
                PartidaId = partidaId,
                NodoPartidaId = nodoPartidaId,
                TropasAtacantes = JsonSerializer.Serialize(tropasAtacantes.Select(t => new { t.Tipo, t.Cantidad })),
                TropasDefensoras = JsonSerializer.Serialize(tropasDefensoras.Select(t => new { t.Tipo, t.Cantidad }))
            };

            var fuerzaAtacante = CalcularFuerza(tropasAtacantes, tropasDefensoras);
            var fuerzaDefensora = CalcularFuerza(tropasDefensoras, tropasAtacantes);

            if (fuerzaAtacante > fuerzaDefensora)
            {
                combate.ResultadoCombate = JsonSerializer.Serialize(new { ganador = "atacante", fuerzaAtacante, fuerzaDefensora });
            }
            else
            {
                combate.ResultadoCombate = JsonSerializer.Serialize(new { ganador = "defensor", fuerzaAtacante, fuerzaDefensora });
            }

            _context.Combates.Add(combate);
            await _context.SaveChangesAsync();

            return combate;
        }

        public async Task<List<Combate>> ObtenerCombatesPartidaAsync(int partidaId)
        {
            return await _context.Combates
                .Where(c => c.PartidaId == partidaId)
                .Include(c => c.Atacante)
                .Include(c => c.Defensor)
                .ToListAsync();
        }

        public async Task<Combate?> ObtenerCombateAsync(int combateId)
        {
            return await _context.Combates
                .Include(c => c.Atacante)
                .Include(c => c.Defensor)
                .FirstOrDefaultAsync(c => c.Id == combateId);
        }

        public bool CalcularVentaja(TipoTropa atacante, TipoTropa defensor)
        {
            return (atacante == TipoTropa.Triangulo && defensor == TipoTropa.Cuadrado) ||
                   (atacante == TipoTropa.Cuadrado && defensor == TipoTropa.Circulo) ||
                   (atacante == TipoTropa.Circulo && defensor == TipoTropa.Triangulo);
        }

        public int CalcularDaño(List<Tropa> tropasAtacantes, List<Tropa> tropasDefensoras)
        {
            int daño = 0;
            
            foreach (var atacante in tropasAtacantes)
            {
                foreach (var defensor in tropasDefensoras)
                {
                    if (CalcularVentaja(atacante.Tipo, defensor.Tipo))
                    {
                        daño += atacante.Cantidad * 2;
                    }
                    else
                    {
                        daño += atacante.Cantidad;
                    }
                }
            }

            return daño;
        }

        private int CalcularFuerza(List<Tropa> tropasAtacantes, List<Tropa> tropasDefensoras)
        {
            int fuerza = 0;
            
            foreach (var atacante in tropasAtacantes)
            {
                int fuerzaTropa = atacante.Cantidad;
                
                foreach (var defensor in tropasDefensoras)
                {
                    if (CalcularVentaja(atacante.Tipo, defensor.Tipo))
                    {
                        fuerzaTropa = (int)(fuerzaTropa * 1.5);
                        break;
                    }
                }
                
                fuerza += fuerzaTropa;
            }

            return fuerza;
        }
    }
}