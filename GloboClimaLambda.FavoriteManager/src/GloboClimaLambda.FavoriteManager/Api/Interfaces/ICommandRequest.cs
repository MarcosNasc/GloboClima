namespace GloboClimaLambda.FavoriteManager.Api.Interfaces
{
    public interface IRequest
    {
        
    }
    public interface IRequest<T> : IRequest
    {
        T MapToCommandOrQuery();
    }
}