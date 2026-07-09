using BaseApi;
using BaseApi.Infra.Data;

namespace MeuDicionarioNovo.Infra.Startup
{
    public static class DependencyInjectionConfigExtensions
    {
        public static void RegisterServices(this IServiceCollection services)
        {
            services.AddHttpContextAccessor();

            services.AddAutoMapper(cfg =>{ cfg.AddMaps(AssemblyReference.Assembly); });

            services.AddMediatR(c => c.RegisterServicesFromAssemblies(AssemblyReference.Assembly));

            services.AddDbContext<ApplicationDbContex>();
        }
    }
}
