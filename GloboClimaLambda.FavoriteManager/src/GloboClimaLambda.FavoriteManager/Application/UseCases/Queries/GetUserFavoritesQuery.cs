namespace GloboClimaLambda.FavoriteManager.Application.UseCases.Queries
{
    public class GetUserFavoritesQuery
    {
        public string UserId { get; set; }
        public string? FavoriteType { get; set; }
    }
}
