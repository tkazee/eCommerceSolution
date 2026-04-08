using eCommerce.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Core.RepositoryContracts
{
    /// <summary>
    /// Contract to be implemented by the UsersRepository class, which will handle data access related to user entities in the eCommerce application.
    /// </summary>
    public interface IUsersRepository
    {
        /// <summary>
        /// this is Async method thus we return type is Task
        /// method to add a user to the data store and return the added user
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        Task<ApplicationUser?> GetUserByEmailAsync(ApplicationUser user);
        // if application user is not found we return null so we use nullable type(?)

        Task<ApplicationUser?> GetUserByEmailAndPassword(string? email, string? password);
    }
}
