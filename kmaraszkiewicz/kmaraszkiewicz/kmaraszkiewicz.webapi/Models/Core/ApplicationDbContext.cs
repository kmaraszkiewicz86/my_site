using kmaraszkiewicz.webapi.Models.Core;
using Microsoft.AspNet.Identity.EntityFramework;

namespace kmaraszkiewicz.webapi.Models
{
	/// <summary>
	/// Create connection to auth database
	/// </summary>
	/// <seealso cref="Microsoft.AspNet.Identity.EntityFramework.IdentityDbContext{kmaraszkiewicz.webapi.Models.Core.ApplicationUser}" />
	public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
		/// <summary>
		/// Initializes a new instance of the <see cref="ApplicationDbContext"/> class.
		/// </summary>
		public ApplicationDbContext()
            : base("DefaultConnection", throwIfV1Schema: false)
        {
        }

		/// <summary>
		/// Creates this instance.
		/// </summary>
		/// <returns></returns>
		public static ApplicationDbContext Create()
        {
            return new ApplicationDbContext();
        }
    }
}