using Microsoft.Extensions.DependencyInjection;
using QCteam.SharedKernel;

namespace QCteam.Infrastructure.Storage;

public static class StorageExtensions
{
    public static IServiceCollection AddLocalFileStorage(this IServiceCollection services, string rootPath)
    {
        services.AddSingleton<IFileStorage>(new LocalFileStorage(rootPath));
        return services;
    }
}
