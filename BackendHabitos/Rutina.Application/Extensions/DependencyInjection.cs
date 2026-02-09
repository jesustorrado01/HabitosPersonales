using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Rutina.Application.Services.Frequency;
using Rutina.Application.Services.Habit;
using Rutina.Application.Services.Register;
using Rutina.Application.Services.Report;
using Rutina.Application.Services.Traceability;

namespace Rutina.Application.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationLayer(this IServiceCollection services)
        {
            services.AddScoped<RegistroServicio>();
            services.AddScoped<FrecuenciaServicio>();
            services.AddScoped<HabitoServicio>();
            services.AddScoped<ReporteServicio>();
            services.AddScoped<TrazabilidadServicio>();

            return services;
        }
    }
}
