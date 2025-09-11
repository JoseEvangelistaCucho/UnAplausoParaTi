using FluentValidation;
using System.Reflection;
using UnAplausoParaTi.Application;
using UnAplausoParaTi.Application.Common;
using UnAplausoParaTi.Application.DataBase;
using UnAplausoParaTi.Logger;

namespace UnAplausoParaTi.Infraestructure
{
    public static class DependencyInyection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            

            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            
            services.AddScoped<ProcessExecutionContextExtensions>();
            services.AddScoped(typeof(Log));
            string cadenaConexion = configuration.GetConnectionString("OracleConnection");
            string cadenaConexionSQL = configuration.GetConnectionString("SQLConnection");
            services.AddScoped<IConexionBD>(_ => new ConexionBD(cadenaConexion, cadenaConexionSQL));

            return services;
        }
    }
}
