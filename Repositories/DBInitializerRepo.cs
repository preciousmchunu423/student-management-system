// Programmer name : Mchunu P, Mdolo K, Jokazi N, Mochai L
// Student nr : 222078878, 223088602, 223060076, 222046558
// Purpose : Repository class that seeds the database with initial student data if the Students table is empty

using ASPNETCore_DB.Data;
using ASPNETCore_DB.Interfaces;
using ASPNETCore_DB.Models;

namespace ASPNETCore_DB.Repositories
{
    public class DBInitializerRepo : IDBInitializer
    {
        //Name : void Initialize(SQLiteDBContext context)
        //Purpose : Seeds the database with three default student records if no students exist
        //Re-use : None
        //Method Parameters : SQLiteDBContext context - the database context to seed
        //Output Type : None
        public void Initialize(SQLiteDBContext context)
        {
            context.Database.EnsureCreated();

            if (context.Students.Any())
            {
                return;   // DB has been seeded
            } // end if

            var students = new Student[]
            {
                new Student{StudentNumber="2021000001",FirstName="Alexander",Surname = "May",
                EnrollmentDate=DateTime.Parse("2021-02-03"), Photo = "DefaultPic.png", Email="DefaultEmail@gmail.com" },
                new Student{StudentNumber="2012000002",
                FirstName="Meredith",Surname="Alonso",EnrollmentDate=DateTime.Parse("2021-02-01"), Photo = "DefaultPic.png", Email="DefaultEmail@gmail.com" },
                new Student{StudentNumber="2021000003",
                FirstName="Arturo",Surname="Anand",EnrollmentDate=DateTime.Parse("2021-02-04"), Photo = "DefaultPic.png", Email="DefaultEmail@gmail.com" }
            }; // end array

            foreach (Student s in students)
            {
                context.Students.Add(s);
            } // end foreach

            context.SaveChanges();
        } // end method
    } // end class
} // end namespace