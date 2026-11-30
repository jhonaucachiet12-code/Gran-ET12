using System.Data;
using MySqlConnector;
using Scalar.AspNetCore;
using GranDT.Core.Model;
using MinimalAPI.Controllers;
using GranDT.Core.Gran_DT.ConDapper;
using GranDT.Core.Model.IRepos;
/*
var builder = WebApplication.CreateBuilder(args);

//  Obtener la cadena de conexión desde appsettings.json
var connectionString = builder.Configuration.GetConnectionString("Server=localhost;Database=bd_GranET;Uid=5to_agbd;Pwd=Trigg3rs!;");


//  Registrando IDbConnection para que se inyecte como dependencia
//  Cada vez que se inyecte, se creará una nueva instancia con la cadena de conexión
builder.Services.AddScoped<IDbConnection>(sp => new MySqlConnection(connectionString));

//Cada vez que necesite la interfaz, se va a instanciar automaticamente AdoDapper y se va a pasar al metodo de la API
builder.Services.AddScoped<IRepoEquipo, RepoEquipo>();

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // 2. Scalar moderno se acopla automáticamente a la ruta configurada arriba
    app.MapScalarApiReference();
}

app.MapGet("/api/Equipo", async (IRepoEquipo repo) =>
     repo.ObtenerEquipos());

app.MapGet("/api/Equipo/{id}", async (IRepoEquipo repo) =>
     repo.ObtenerEquipoPorId(1));


app.MapPost("/api/Equipo", async (Equipo equipo, IRepoEquipo repo) =>
{
    repo.AgregarEquipo(equipo);

    return Results.Created($"/api/Equipo", equipo);
});


app.MapPut("/api/Equipo/{id}", async (byte id, Equipo equipo, IRepoEquipo repo) =>
{
    var todo =  repo.ObtenerEquipoPorId(id);

    if (todo is null) return Results.NotFound();

    todo.Nombre = equipo.Nombre;
    

    repo.ActualizarEquipo(equipo);

    return Results.NoContent();
});

app.MapDelete("/api/Equipo/{id}", async (byte id, IRepoEquipo repo) =>
{
    if ( repo.ObtenerEquipoPorId(id) is Equipo equipo)
    {
        repo.EliminarEquipo(1);
        return Results.NoContent();
    }

    return Results.NotFound();
});

app.Run();

*/