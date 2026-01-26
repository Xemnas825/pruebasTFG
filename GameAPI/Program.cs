using Microsoft.EntityFrameworkCore;
using GameAPI.Data;
using GameAPI.Services;
using GameAPI.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database
builder.Services.AddDbContext<GameDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// SignalR for real-time communication
builder.Services.AddSignalR();

// Services
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<IPartidaService, PartidaService>();
builder.Services.AddScoped<ITropaService, TropaService>();
builder.Services.AddScoped<IMapaService, MapaService>();
builder.Services.AddScoped<ICombateService, CombateService>();
builder.Services.AddScoped<ITierService, TierService>();
builder.Services.AddScoped<INodoService, NodoService>();
builder.Services.AddScoped<IMovimientoTropaService, MovimientoTropaService>();
builder.Services.AddScoped<IPartidaJugadorService, PartidaJugadorService>();
builder.Services.AddScoped<INodoPartidaService, NodoPartidaService>();
builder.Services.AddScoped<IMatchmakingService, MatchmakingService>();

//Para el cors
string MyAllowSpecificOrigins = "MiPoliticaDejaATodos";
builder.Services.AddCors(options =>
{
    //Se puede configuara para que unos pocos entren, pero aqui no es el caso
    options.AddPolicy(name: MyAllowSpecificOrigins,
                      policy =>
                      {
                          policy.AllowAnyOrigin()
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                      });
});

var app = builder.Build();

// Crear base de datos automáticamente
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<GameDbContext>();
    try
    {
        context.Database.EnsureCreated();
        
        // Insertar datos iniciales si no existen
        if (!context.Tiers.Any())
        {
            context.Tiers.AddRange(
                new Tier { Nombre = "Bronce", PuntosMinimos = 0, PuntosMaximos = 999 },
                new Tier { Nombre = "Plata", PuntosMinimos = 1000, PuntosMaximos = 1999 }
            );
            context.SaveChanges();
        }
        
        if (!context.Mapas.Any())
        {
            var mapa = new Mapa { Nombre = "Mapa Básico", Ancho = 5, Alto = 5 };
            context.Mapas.Add(mapa);
            context.SaveChanges();
            
            context.Nodos.AddRange(
                new Nodo { PosicionX = 0, PosicionY = 0, Tipo = TipoNodo.Base, BitcoinsGenerados = 2, MapaId = mapa.Id },
                new Nodo { PosicionX = 4, PosicionY = 4, Tipo = TipoNodo.Base, BitcoinsGenerados = 2, MapaId = mapa.Id },
                new Nodo { PosicionX = 2, PosicionY = 2, Tipo = TipoNodo.Conquistable, BitcoinsGenerados = 2, MapaId = mapa.Id }
            );
            context.SaveChanges();
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error inicializando BD: {ex.Message}");
    }
}

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseCors(MyAllowSpecificOrigins);
app.UseAuthorization();
app.MapControllers();

// SignalR Hub
app.MapHub<GameHub>("/gameHub");

app.Run();