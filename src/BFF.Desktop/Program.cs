using BFF.Shared;
using BFF.Shared.Services.Catalog;

var builder = WebApplication.CreateBuilder(args);

// 1. Déclarer la politique CORS
var corsPolicyName = "AllowFrontendDev";

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: corsPolicyName, policy =>
    {
        policy.WithOrigins("http://localhost:5173") // origine du front Vite
            .AllowAnyHeader()
            .AllowAnyMethod();
        // Si tu utilises des cookies / auth avec credentials :
        // .AllowCredentials();
    });
});
 

// Auth/Cookies viendront plus tard.
// CORS: on évite si le front est servi par la BFF, sinon on ouvrira aux origines voulues.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddBFFShared(builder.Configuration);

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Exemple d’endpoint BFF qui agrège/simplifie pour le front Desktop
app.MapGet("/bff/products", async (ICatalogService catalogService) =>
{
    var products = await catalogService.GetProducts();
    return Results.Ok(products);
});

app.Run();