// Programmer name : Mchunu P, Mdolo K, Jokazi N, Mochai L
// Student nr : 222078878, 223088602, 223060076, 222046558
// Purpose : Database context class for SQLite that manages the Student table

using ASPNETCore_DB.Models;
using Microsoft.EntityFrameworkCore;

namespace ASPNETCore_DB.Data
{
    public class SQLiteDBContext : DbContext
    {
        //Name : SQLiteDBContext(DbContextOptions<SQLiteDBContext> options)
        //Purpose : Constructor that initializes the SQLite database context with options
        //Re-use : None
        //Method Parameters : DbContextOptions<SQLiteDBContext> options - configuration options for the database context
        //Output Type : None
        public SQLiteDBContext(DbContextOptions<SQLiteDBContext> options) : base(options)
        {
        } // end method

        //Name : property DbSet<Student> Students
        //Purpose : Represents the Students table in the database
        //Re-use : none
        //Input Parameter : none
        //Output Type : DbSet<Student> - collection of Student entities
        public DbSet<Student> Students { get; set; }

        //Name : void OnModelCreating(ModelBuilder modelBuilder)
        //Purpose : Configures the Student entity to map to the "Student" table
        //Re-use : None
        //Method Parameters : ModelBuilder modelBuilder - used to configure entity mappings
        //Output Type : None
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>().ToTable("Student");
        } // end method
    } // end class
} // end namespace