using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

// 1. Configuración de MongoDB
var mongoConnectionString = builder.Configuration.GetConnectionString("MongoDB");
builder.Services.AddSingleton<IMongoClient>(_ => 
    new MongoClient(mongoConnectionString));
builder.Services.AddSingleton<IMongoDatabase>(sp => 
    sp.GetRequiredService<IMongoClient>().GetDatabase("GraphQLPoligranDB"));

// 2. Registro del Servicio GraphQL
builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>()
    .AddMutationType<Mutation>();

var app = builder.Build();

app.MapGraphQL();

app.Run();

// Definición del Tipo Query
public class Query
{
    public string Hello() => "Hola, mundo con MongoDB!";

    [GraphQLName("getBooks")]
    public List<Book> GetBooks([Service] IMongoDatabase db) 
        => db.GetCollection<Book>("Books").Find(FilterDefinition<Book>.Empty).ToList();

    [GraphQLName("getBookByTitle")]
    public Book? GetBookByTitle([Service] IMongoDatabase db, string title) 
        => db.GetCollection<Book>("Books").Find(b => b.Title == title).FirstOrDefault();
        
    public int RollDice() => new Random().Next(1, 7);
}

// Definición del Tipo Mutation
public class Mutation
{
    // Crear: Agrega un nuevo libro (ahora con Bio opcional)
    public async Task<Book> AddBook([Service] IMongoDatabase db, string title, string authorName, string? authorBio = null)
    {
        var book = new Book 
        { 
            Title = title, 
            Author = new Author { Name = authorName, Bio = authorBio } 
        };
        await db.GetCollection<Book>("Books").InsertOneAsync(book);
        return book;
    }

    public async Task<Book?> UpdateBook([Service] IMongoDatabase db, string id, string newTitle)
    {
        var filter = Builders<Book>.Filter.Eq(b => b.Id, id);
        var update = Builders<Book>.Update.Set(b => b.Title, newTitle);
        var options = new FindOneAndUpdateOptions<Book> { ReturnDocument = ReturnDocument.After };
        
        return await db.GetCollection<Book>("Books").FindOneAndUpdateAsync(filter, update, options);
    }

    public async Task<bool> DeleteBook([Service] IMongoDatabase db, string id)
    {
        var result = await db.GetCollection<Book>("Books").DeleteOneAsync(b => b.Id == id);
        return result.DeletedCount > 0;
    }
}

// Modelos (Entidades)
public class Book
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    
    public string Title { get; set; } = null!;
    public Author Author { get; set; } = null!;
}

public class Author
{
    public string Name { get; set; } = null!;
    public string? Bio { get; set; }
}
