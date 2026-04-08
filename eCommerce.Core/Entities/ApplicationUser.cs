using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Core.Entities
{
    /// <summary>
    /// Define the ApplicationUser entity which represents a user in the eCommerce system.
    /// </summary>
    public class ApplicationUser
    {
        public Guid UserId { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? PersonName { get; set; }
        public string? Gender { get; set; }
        
        //public ApplicationUser() : this(default, default, default, default, default)
        //{

        //}

        //public ApplicationUser(object value1, object value2, object value3, object value4, object value5)
        //{
        //    this.value1 = default;
        //    this.value2 = default;
        //    this.value3 = default;
        //    this.value4 = default;
        //    this.value5 = default;
        //}
    }
}
