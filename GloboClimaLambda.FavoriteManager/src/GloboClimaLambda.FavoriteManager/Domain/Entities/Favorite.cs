namespace GloboClimaLambda.FavoriteManager.Domain.Entities
{
    public class Favorite : BaseEntity
    {
        public string UserId { get; private set; }      
        public string FavoriteType { get; private set; }
        public string FavoriteKey { get; private set; }
        public string Data { get; private set; }        

        public Favorite() { }

        public Favorite(string userId, string favoriteType, string data)
        {
            UserId = userId;
            FavoriteType = favoriteType;
            FavoriteKey = $"{FavoriteType}#{Id}";
            Data = data;
        }
    }
}
