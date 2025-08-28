using GloboClimaLambda.FavoriteManager;

[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("GloboClimaLambda.FavoriteManager.IntegrationTests")]

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();

builder.Services
    .AddAllowCors()
    .AddServices()
    .AddUseCaseHandlers()
    .AddRepositories()
    .AddSwaggerDocumentation()
    .AddJwtAuthentication(builder.Configuration);

var app = builder.Build();

app.UseHttpsRedirection();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment() || app.Environment.EnvironmentName == "Local")
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();

public partial class Program { }


