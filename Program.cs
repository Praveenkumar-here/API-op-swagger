var builder = WebApplication.CreateBuilder(args);

// Adding Swagger services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Enable Swagger UI only in development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


// Sample in-memory data
var games = new List<Game>
{
    new Game { Id = 1, Name = "Chess", Genre = "Strategy" },
    new Game { Id = 2, Name = "Pandemic", Genre = "Cooperative" },
    new Game { Id = 3, Name = "Catan", Genre = "Strategy" }
};

// Define minimal API endpoints
app.MapGet("/games", () => games)
    .WithName("GetAllGames")
    .WithTags("Games");

app.MapGet("/games/{id}", (int id) =>
    games.Find(game => game.Id == id) is Game game
    ? Results.Ok(game)
    : Results.NotFound())
    .WithName("GetGameById")
    .WithTags("Games");


app.Run();
