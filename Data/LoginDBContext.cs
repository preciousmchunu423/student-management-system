// Programmer name : Mchunu P, Mdolo K, Jokazi N, Mochai L
// Student nr : 222078878, 223088602, 223060076, 222046558
// Purpose : Database context class for ASP.NET Core Identity that manages user authentication tables

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ASPNETCore_DB.Data
{
    public class LoginDBContext : IdentityDbContext
    {
        //Name : LoginDBContext(DbContextOptions<LoginDBContext> options)
        //Purpose : Constructor that initializes the Identity database context with options
        //Re-use : None
        //Method Parameters : DbContextOptions<LoginDBContext> options - configuration options for the database context
        //Output Type : None
        public LoginDBContext(DbContextOptions<LoginDBContext> options) : base(options)
        {

        } // end method
    } // end class
} // end namespace