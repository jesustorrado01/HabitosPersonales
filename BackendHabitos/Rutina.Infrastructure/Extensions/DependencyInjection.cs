using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Rutina.Application.Interfaces;
using Rutina.Infrastructure.Data;
using Rutina.Infrastructure.Repositories;

namespace Rutina.Infrastructure.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureLayer(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            services.AddDbContext<HabitoUsuarioContext>(options => options.UseSqlServer(connectionString));

            services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
            services.AddScoped<IFrecuenciaRepositorio, FrecuenciaRepositorio>();
            services.AddScoped<IHabitoRepositorio, HabitoRepositorio>();
            services.AddScoped<IReporteRepositorio, ReporteRepositorio>();
            services.AddScoped<ITrazabilidadRepositorio, TrazabilidadRepositorio>();

            return services;
        }
    }
}
