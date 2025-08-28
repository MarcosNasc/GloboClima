using GloboClimaLambda.FavoriteManager.Api.DTOs.Requests;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

public class ExtraSchemasDocumentFilter : IDocumentFilter
{
    public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
    {
        context.SchemaGenerator.GenerateSchema(typeof(GetFavoriteRequest), context.SchemaRepository);
        context.SchemaGenerator.GenerateSchema(typeof(GetUserFavoritesRequest), context.SchemaRepository);
    }
}