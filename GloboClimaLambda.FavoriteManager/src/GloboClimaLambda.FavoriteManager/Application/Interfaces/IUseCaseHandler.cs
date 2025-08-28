namespace GloboClimaLambda.FavoriteManager.Application.Interfaces
{
    public interface IUseCaseHandler<TRequest>
    {
        Task HandleAsync(TRequest request);
    }

    public interface IUseCaseHandler<TRequest, TResponse>
    {
        Task<TResponse> HandleAsync(TRequest request);
    }
}