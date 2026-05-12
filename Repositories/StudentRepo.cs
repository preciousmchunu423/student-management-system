// Programmer name : Mchunu P, Mdolo K, Jokazi N, Mochai L
// Student nr : 222078878, 223088602, 223060076, 222046558
// Purpose : Repository class that implements all student data access operations using SQLite database

using ASPNETCore_DB.Data;
using ASPNETCore_DB.Interfaces;
using ASPNETCore_DB.Models;

namespace ASPNETCore_DB.Repositories
{
    public class StudentRepo : IStudent
    {
        private readonly SQLiteDBContext _context;

        //Name : StudentRepo(SQLiteDBContext context)
        //Purpose : Constructor that initializes the database context
        //Re-use : None
        //Method Parameters : SQLiteDBContext context - the database context for student operations
        //Output Type : None
        public StudentRepo(SQLiteDBContext context)
        {
            _context = context;
        } // end method

        //Name : Student Create(Student student)
        //Purpose : Adds a new student record to the database
        //Re-use : None
        //Method Parameters : Student student - the student object to add
        //Output Type : Student - the created student object
        public Student Create(Student student)
        {
            _context.Add(student);
            _context.SaveChanges();
            return student;
        } // end method

        //Name : bool Delete(Student student)
        //Purpose : Removes a student record from the database
        //Re-use : IsExist()
        //Method Parameters : Student student - the student object to delete
        //Output Type : bool - true if student still exists after deletion, false if deletion successful
        public bool Delete(Student student)
        {
            _context.Remove(student);
            _context.SaveChanges();
            return IsExist(student.StudentNumber);
        } // end method

        //Name : Student Details(string id)
        //Purpose : Retrieves a specific student record by student number
        //Re-use : None
        //Method Parameters : string id - the student number to search for
        //Output Type : Student - the student object if found, otherwise null
        public Student Details(string id)
        {
            var student = _context.Students?.FirstOrDefault(x => x.StudentNumber == id);
            return student;
        } // end method

        //Name : Student ByEmail(string id)
        //Purpose : Retrieves a specific student record by email address
        //Re-use : None
        //Method Parameters : string id - the email address to search for
        //Output Type : Student - the student object if found, otherwise null
        public Student ByEmail(string id)
        {
            var student = _context.Students?.FirstOrDefault(x => x.Email == id);
            return student;
        } // end method

        //Name : Student Edit(Student student)
        //Purpose : Updates an existing student record in the database
        //Re-use : None
        //Method Parameters : Student student - the student object with updated values
        //Output Type : Student - the updated student object
        public Student Edit(Student student)
        {
            _context.Update(student);
            _context.SaveChanges();
            return student;
        } // end method

        //Name : IQueryable<Student> GetStudents(string searchString, string sortOrder)
        //Purpose : Retrieves a filtered and sorted list of all students
        //Re-use : None
        //Method Parameters : string searchString - optional search term to filter by student number
        //                    string sortOrder - determines the sort order of the results
        //Output Type : IQueryable<Student> - queryable collection of filtered and sorted students
        public IQueryable<Student> GetStudents(string searchString, string sortOrder)
        {
            var student = _context.Students
               .ToList();

            if (!String.IsNullOrEmpty(searchString))
            {
                student = student.Where(s => s.StudentNumber.Contains(searchString)).ToList();
            } // end if

            switch (sortOrder)
            {
                case "number_desc":
                    student = student.OrderByDescending(s => s.StudentNumber).ToList();
                    break;
                case "name_desc":
                    student = student.OrderByDescending(s => s.Surname).ToList();
                    break;
                case "Date":
                    student = student.OrderBy(s => s.EnrollmentDate).ToList();
                    break;
                case "date_desc":
                    student = student.OrderByDescending(s => s.EnrollmentDate).ToList();
                    break;
                default:
                    student = student.OrderBy(s => s.Surname).ToList();
                    break;
            } // end switch

            return student.AsQueryable();
        } // end method

        //Name : bool IsExist(string id)
        //Purpose : Checks whether a student with the given student number exists in the database
        //Re-use : Details()
        //Method Parameters : string id - the student number to check
        //Output Type : bool - true if student exists, false if not
        public bool IsExist(string id)
        {
            Student existStudent = Details(id);
            if (existStudent != null)
            {
                return true;
            } // end if
            return false;
        } // end method
    } // end class
} // end namespace