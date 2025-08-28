namespace GloboClima.Blazor.Models
{
    public class FavoriteViewModel
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public string FavoriteType { get; set; }
        public string FavoriteKey { get; set; }
        public string Data { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
