using Microsoft.EntityFrameworkCore;
using mapp.Data;
using mapp.Services;
using mapp.Services.Interfaces;

namespace mapp.Extensions;

public static class ServiceCollectionExtensions
{
    // Config para elegir version de mysql y de donde lee las variables de entorno
    public static IServiceCollection AddDatabaseServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseMySql(connectionString, 
                new MySqlServerVersion(new Version(8, 0, 21)),
                mysqlOptions =>
                {
                    mysqlOptions.EnableRetryOnFailure();
                });
        });
        
        return services;
    }

    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IRegistrationService, RegistrationService>();
        services.AddScoped<IEventRepository, EventRepository>();
        services.AddScoped<IEspacioService, EspacioService>();
        services.AddScoped<IActividadService, ActividadService>();
        services.AddScoped<IAsistenciaService, AsistenciaService>();
        services.AddScoped<IReferenteUsmyaService, ReferenteUsmyaService>();
        services.AddScoped<IEfectorUsmyaService, EfectorUsmyaService>();
        services.AddScoped<INotaTrayectoriaService, NotaTrayectoriaService>();
        services.AddScoped<IChatService, ChatService>();
        services.AddScoped<IIntegrantesChatService, IntegrantesChatService>();
        services.AddScoped<IMensajesService, MensajesService>();
        services.AddControllers();
        
        return services;
    }
}
