using PokemonMiniApi.dataBaseClass;
using PokemonMiniApi.Service;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddScoped<PokemonService>();
builder.Services.AddScoped<TrainerService>();
builder.Services.Configure<DataBaseSetting>( 
    builder.Configuration.GetSection("DBSettings") 
); 
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();