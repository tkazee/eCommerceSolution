using eCommerce.Core.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Core.ServiceContracts
{
    public  interface IUserService
    {
        //Method to handle user Login use case and returns an AuthenticationResponse object that contains status of login.
        Task<AuthenticationResponse?> Login(LogginRequest logginRequest);

        /// <summary>
        /// method to handle user registration use case and returns an AuthenticationResponse object that contains status of registration.
        /// </summary>
        /// <param name="registrationRequest"></param>
        /// <returns></returns>
        Task<AuthenticationResponse?> Register(RegisterRequests registrationRequest);
    }
}
