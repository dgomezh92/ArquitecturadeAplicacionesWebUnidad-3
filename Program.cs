using GraphQLPoligran.Data;
using GraphQLPoligran.GraphQL;
using GraphQLPoligran.Repositories;
using GraphQLPoligran.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Configuración de EF Core con SQLite
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Registro de Repositorios (Capa de Persistencia)
builder.Services.AddScoped<IProductoRepository, ProductoRepository>();

// 3. Registro del Servicio GraphQL
builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>()
    .AddMutationType<Mutation>();

// 4. Registro del Servicio gRPC
builder.Services.AddGrpc();

var app = builder.Build();

// Asegurar que la base de datos esté creada
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.EnsureCreated();
}

// Configuración de endpoints
app.MapGraphQL();
app.MapGrpcService<ProductoGrpcService>();

app.MapGet("/", () => "La arquitectura cumple con la Unidad 4: GraphQL en /graphql y gRPC activo.");

app.Run();
