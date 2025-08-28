using Amazon.DynamoDBv2;
using GloboClimaLambda.FavoriteManager.Api.Interfaces;
using GloboClimaLambda.FavoriteManager.Api.Services;
using GloboClimaLambda.FavoriteManager.Application.Interfaces;
using GloboClimaLambda.FavoriteManager.Application.UseCases.Commands;
using GloboClimaLambda.FavoriteManager.Application.UseCases.Handlers;
using GloboClimaLambda.FavoriteManager.Application.UseCases.Queries;
using GloboClimaLambda.FavoriteManager.Domain.Entities;
using GloboClimaLambda.FavoriteManager.Domain.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace GloboClimaLambda.FavoriteManager
{
    public static class ApplicationConfig
    {
        public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(c =>
            {
                c.DocumentFilter<ExtraSchemasDocumentFilter>();
                c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    Description = "JWT Authorization header usando o esquema Bearer. Exemplo: 'Bearer {token}'",
                    Name = "Authorization",
                    In = Microsoft.OpenApi.Models.ParameterLocation.Header,
                    Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
                    Scheme = "bearer"
                });
                c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
                {
                    {
                        new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                        {
                            Reference = new Microsoft.OpenApi.Models.OpenApiReference
                            {
                                Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        new string[] {}
                    }
                });
            });
            return services;
        }

        public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = configuration["Jwt:Issuer"],
                        ValidAudience = configuration["Jwt:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]))
                    };
                });
            return services;
        }

        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddAWSService<IAmazonDynamoDB>();
            services.AddAWSLambdaHosting(LambdaEventSource.HttpApi);
            return services;
        }

        public static IServiceCollection AddUseCaseHandlers(this IServiceCollection services)
        {
            services.AddScoped<IUseCaseHandler<CreateFavoriteCommand, Favorite>, CreateFavoriteHandler>();
            services.AddScoped<IUseCaseHandler<GetFavoriteQuery, Favorite>, GetFavoriteHandler>();
            services.AddScoped<IUseCaseHandler<GetUserFavoritesQuery, List<Favorite>>, GetUserFavoritesHandler>();
            services.AddScoped<IUseCaseHandler<DeleteFavoriteCommand>, DeleteFavoriteHandler>();
            return services;
        }

        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddScoped<IFavoriteRepository, FavoriteRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IAuthService, AuthService>();
            return services;
        }

        public static IServiceCollection AddAllowCors(this IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddDefaultPolicy(policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });
            return services;
        }
    }
}
