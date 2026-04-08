using eCommerce.Core.ServiceContracts;
using eCommerce.Core.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Core
{
    public static class DependencyInjection
    {
        /// <summary>
        /// Extension method to register Core services 
        /// with the dependency injection container.
        ///
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        public static IServiceCollection AddCore(this IServiceCollection services)
        {
            //TODO: Add Service to the IOC container
            // Core services often include data aaccess, cacheing and othet low level components.
            //this is stateless so we use any lifetime here we use Transient because we want a new instance of UserService to be created each time it is requested.
            //ef best to use scoped lifetime for services that interact with the database or have state that should be maintained within a single request, while transient lifetime is suitable for stateless services that can be safely created and disposed of with each request.
            services.AddTransient<IUserService, UserService>();

            return services;
        }
    }
}
