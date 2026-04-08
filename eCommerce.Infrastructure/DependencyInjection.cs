using eCommerce.Core.RepositoryContracts;
using eCommerce.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Infrastructure
{
    public static class DependencyInjection
    {
        /// <summary>
        /// Extension method to register infrastructure services 
        /// with the dependency injection container.
        ///
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            //TODO: Add Service to the IOC container
            // Infrastructure services often include data aaccess, cacheing and othet low level components.
            services.AddScoped<IUsersRepository, UsersRepository>();
            return services;
        }
    }
}
