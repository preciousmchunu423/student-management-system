// Programmer name : Mchunu P, Mdolo K, Jokazi N, Mochai L
// Student nr : 222078878, 223088602, 223060076, 222046558
// Purpose : Interface that defines all student repository operations including CRUD and search

using ASPNETCore_DB.Models;

namespace ASPNETCore_DB.Interfaces
{
    public interface IStudent
    {
        //Name : IQueryable<Student> GetStudents(string searchString, string sortOrder)
        //Purpose : Retrieves a filtered and sorted list of students
        //Re-use : None
        //Method Parameters : string searchString - the search term to filter students
        //                    string sortOrder - the sort order for the list
        //Output Type : IQueryable<Student> - queryable collection of students
        IQueryable<Student> GetStudents(string searchString, string sortOrder);

        //Name : Student Details(string id)
        //Purpose : Retrieves a specific student by student number
        //Re-use : None
        //Method Parameters : string id - the student number to search for
        //Output Type : Student - the student object if found, otherwise null
        Student Details(string id);

        //Name : Student ByEmail(string id)
        //Purpose : Retrieves a specific student by email address
        //Re-use : None
        //Method Parameters : string id - the email address to search for
        //Output Type : Student - the student object if found, otherwise null
        Student ByEmail(string id);

        //Name : Student Create(Student student)
        //Purpose : Adds a new student to the database
        //Re-use : None
        //Method Parameters : Student student - the student object to add
        //Output Type : Student - the created student object
        Student Create(Student student);

        //Name : Student Edit(Student student)
        //Purpose : Updates an existing student in the database
        //Re-use : None
        //Method Parameters : Student student - the student object with updated values
        //Output Type : Student - the updated student object
        Student Edit(Student student);

        //Name : bool Delete(Student student)
        //Purpose : Removes a student from the database
        //Re-use : IsExist()
        //Method Parameters : Student student - the student object to delete
        //Output Type : bool - true if student still exists, false if deleted successfully
        bool Delete(Student student);

        //Name : bool IsExist(string id)
        //Purpose : Checks if a student with the given student number exists
        //Re-use : Details()
        //Method Parameters : string id - the student number to check
        //Output Type : bool - true if student exists, false if not
        bool IsExist(string id);
    } // end interface
} // end namespace