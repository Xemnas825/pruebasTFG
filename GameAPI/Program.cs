using Microsoft.EntityFrameworkCore;
using GameAPI.Data;
using GameAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database
builder.Services.AddDbContext<GameDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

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

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowVueApp", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseCors("AllowVueApp");
app.UseAuthorization();
app.MapControllers();

// SignalR Hub
app.MapHub<GameHub>("/gameHub");

app.Run();