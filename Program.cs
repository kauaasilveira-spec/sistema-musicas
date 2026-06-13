using MusicasAPI.Interfaces;
using MusicasAPI.Models;
using MusicasAPI.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Configuração do CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirTudo", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); // O Passo 1 fez isso aqui funcionar!

// Injeção do Banco e do Repositório com os nomes CORRETOS
builder.Services.AddDbContext<MusicasDbContext>();
builder.Services.AddScoped<IMusicaRepository, MusicaRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Ativar o CORS
app.UseCors("PermitirTudo"); 

app.UseAuthorization();
app.MapControllers();

app.Run();