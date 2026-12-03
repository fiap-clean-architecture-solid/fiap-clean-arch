using ErrorOr;
using FIAP.Fiapfy.Application.Common.Behaviors;
using FIAP.Fiapfy.Application.Playlists.CriarPlaylist;
using FIAP.Fiapfy.Domain.Playlists;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace FIAP.Fiapfy.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
                {
                    cfg.RegisterServicesFromAssemblyContaining(typeof(DependencyInjection));
                    cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
                });

        services.AddValidatorsFromAssemblyContaining(typeof(DependencyInjection));

        return services;
    }
}