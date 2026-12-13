using Gestion_Empleados.Aplication.Departamentos.Queries.ObtenerDepartamentos;
using Gestion_Empleados.Aplication.Interfaces;
using Gestion_Empleados.Aplication.Persitence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion_Empleados.Infraestructure.DependencyInjection
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfraestructure(
            this IServiceCollection services,
            IConfiguration configuration){

            var connectionString = configuration.GetConnectionString("DefaultConnection");
            services.AddDbContext<ApplicationDbContext>
                (options =>
                 options.UseMySql(
                     connectionString,
                     ServerVersion.AutoDetect(connectionString)
                     )
                );
            services.AddScoped<IApplicationDbContext>
                (provider => 
                provider.GetRequiredService<ApplicationDbContext>());
            services.AddScoped<ObtenerDepartamentoHandler>();


            return services;

        }
    }
}
