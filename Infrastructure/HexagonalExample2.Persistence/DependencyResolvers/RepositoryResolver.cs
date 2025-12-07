using HexagonalExample2.Domain.SecondaryPorts;
using HexagonalExample2.Persistence.EFRepositories;
using Microsoft.Extensions.DependencyInjection;

namespace HexagonalExample2.Persistence.DependencyResolvers
{
    public static class RepositoryResolver
    {
        public static void AddRepositoryService(this IServiceCollection services)
        {
            services.AddScoped<IBookRepository, BookRepository>();
            services.AddScoped<IAuthorRepository, AuthorRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<ITagRepository, TagRepository>();
            services.AddScoped<IBookTagRepository, BookTagRepository>();
        }
    }
}

