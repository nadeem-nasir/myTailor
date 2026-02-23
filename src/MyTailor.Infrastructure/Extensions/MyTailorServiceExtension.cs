using Microsoft.Extensions.DependencyInjection;
//using MyTailor.Core.ServiceInterfaces;
using MyTailor.Core.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyTailor.Infrastructure.Extensions
{
    public static class MyTailorServiceExtension
    {
        public static IServiceCollection AddMyTailorServiceExtension(this IServiceCollection services)
        {
            services.AddMyTailorRepositoryExtension();

            //Services
            //services.AddTransient<ICountryService, CountryService>();
            //services.AddTransient<ITailorOrderService, TailorOrderService>();


            return services;
        }
    }
}
