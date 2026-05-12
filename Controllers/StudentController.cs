// Programmer name : Mchunu P, Mdolo K, Jokazi N, Mochai L
// Student nr : 222078878, 223088602, 223060076, 222046558
// Purpose : Controller that handles all student-related CRUD operations with role-based authorization (Admin/User)

using ASPNETCore_DB.Interfaces;
using ASPNETCore_DB.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ASPNETCore_DB.Controllers
{
    [TypeFilter(typeof(CustomExceptionFilter))]
    public class StudentController : Controller
    {
        private readonly IStudent _studentRepo;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IWebHostEnvironment _webHostEnvironment;

        //Name : StudentController(IStudent studentRepo, IHttpContextAccessor httpContextAccessor, IWebHostEnvironment webHostEnvironment)
        //Purpose : Constructor that initializes the student repository, HTTP context accessor, and web host environment
        //Re-use : None
        //Method Parameters : IStudent studentRepo - repository for student data operations
        //                    IHttpContextAccessor httpContextAccessor - provides access to HTTP context
        //                    IWebHostEnvironment webHostEnvironment - provides web root path information
        //Output Type : None
        public StudentController(IStudent studentRepo, IHttpContextAccessor httpContextAccessor,
        IWebHostEnvironment webHostEnvironment)
        {
            try
            {
                _studentRepo = studentRepo;
                _httpContextAccessor = httpContextAccessor;
                _webHostEnvironment = webHostEnvironment;
            } // end try
            catch (Exception ex)
            {
                throw new Exception("Constructor not initialized - IStudent studentRepo");
            } // end catch

        } // end method

        //Name : IActionResult Index(string sortOrder, string currentFilter, string searchString, int? pageNumber)
        //Purpose : Displays a paginated and sortable list of all students (Admin only)
        //Re-use : _studentRepo.GetStudents()
        //Method Parameters : string sortOrder - determines sorting order of the list
        //                    string currentFilter - current search filter value
        //                    string searchString - value to search for in student records
        //                    int? pageNumber - current page number for pagination
        //Output Type : IActionResult - the Index view with paginated student list
        [Authorize(Roles = "Admin")]
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int? pageNumber)
        {
            pageNumber = pageNumber ?? 1;
            int pageSize = 3;

            ViewData["CurrentSort"] = sortOrder;
            ViewData["StudentNumberSortParm"] = String.IsNullOrEmpty(sortOrder) ? "number_desc" : "";
            ViewData["NameSortParm"] = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewData["DateSortParm"] = sortOrder == "Date" ? "date_desc" : "Date";

            if (searchString != null)
            {
                pageNumber = 1;
            } // end if
            else
            {
                searchString = currentFilter;
            } // end else

            ViewData["CurrentFilter"] = searchString;

            ViewResult viewResult = View();

            try
            {
                viewResult = View(PaginatedList<Student>.Create(_studentRepo.GetStudents(searchString, sortOrder).AsNoTracking(), pageNumber ?? 1, pageSize));
            } // end try
            catch (Exception ex)
            {
                throw new Exception("No student records detected");
            } // end catch

            return viewResult;
        } // end method

        //Name : IActionResult Details(string id)
        //Purpose : Displays detailed information of a specific student by ID or by email if ID is null
        //Re-use : _studentRepo.ByEmail(), _studentRepo.Details()
        //Method Parameters : string id - the student number of the student to display (optional)
        //Output Type : IActionResult - the Details view with student information
        public IActionResult Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                var student = _studentRepo.ByEmail(this.User.Identity.Name.ToString());
                return View(student);
            } // end if
            else
            {
                var student = _studentRepo.Details(id);
                return View(student);
            } // end else
        } // end method

        //Name : IActionResult Create()
        //Purpose : Displays the create student form with default photo (User only)
        //Re-use : _studentRepo.ByEmail()
        //Method Parameters : None
        //Output Type : IActionResult - the Create view with empty student model or redirects to Details if student exists
        [Authorize(Roles = "User")]
        [HttpGet]
        public IActionResult Create()
        {
            var studentExist = _studentRepo.ByEmail(this.User.Identity.Name.ToString());

            if (studentExist != null)
            {
                return RedirectToAction("Details", "Student", studentExist.StudentNumber);
            } // end if
            else
            {
                Student student = new Student();
                string fileName = "default.PNG";
                student.Photo = fileName;
                return View(student);
            } // end else
        } // end method

        //Name : IActionResult Create(Student student)
        //Purpose : Processes the creation of a new student with photo upload (User only)
        //Re-use : _studentRepo.Create()
        //Method Parameters : Student student - the student object containing all form data including photo
        //Output Type : IActionResult - redirects to Index after successful creation
        [Authorize(Roles = "User")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Student student)
        {
            var files = HttpContext.Request.Form.Files;
            string webRootPath = _webHostEnvironment.WebRootPath;
            string upload = webRootPath + WebConstants.ImagePath;
            string fileName = Guid.NewGuid().ToString();
            string extension = Path.GetExtension(files[0].FileName);

            using (var fileStream = new FileStream(Path.Combine(upload, fileName + extension), FileMode.Create))
            {
                files[0].CopyTo(fileStream);
            } // end using

            student.Photo = fileName + extension;

            try
            {
                if (ModelState.IsValid)
                {
                    _studentRepo.Create(student);
                } // end if
            } // end try
            catch(Exception ex)
            {
                throw new Exception("Student Record not saved");
            }


            var studentExist = _studentRepo.ByEmail(this.User.Identity.Name.ToString());

            if(studentExist != null)
            {
                return RedirectToAction("Details", "Student", new { id = studentExist.StudentNumber });
            }
            else
            {
                return RedirectToAction("Create");
            }
        } // end method

        //Name : IActionResult Edit(string id)
        //Purpose : Displays the edit student form for a specific student (User only)
        //Re-use : _studentRepo.Details()
        //Method Parameters : string id - the student number of the student to edit
        //Output Type : IActionResult - the Edit view with student data
        [Authorize(Roles = "User")]
        [HttpGet]
        public IActionResult Edit(string id)
        {
            ViewResult viewDetail = View();
            try
            {
                viewDetail = View(_studentRepo.Details(id));
            } // end try
            catch (Exception ex)
            {
                throw new Exception("Student detail not found");
            } // end catch
            return viewDetail;
        } // end method

        //Name : IActionResult Edit(Student student, string photoName)
        //Purpose : Processes editing of a student with optional photo replacement (User only)
        //Re-use : _studentRepo.Edit()
        //Method Parameters : Student student - the updated student object
        //                    string photoName - the existing photo filename to delete if replaced
        //Output Type : IActionResult - redirects to Index after successful edit
        [Authorize(Roles = "User")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Student student, string photoName)
        {
            if (HttpContext.Request.Form.Files.Count > 0)
            {
                var files = HttpContext.Request.Form.Files;
                string webRootPath = _webHostEnvironment.WebRootPath;
                string upload = webRootPath + WebConstants.ImagePath;
                string fileName = Guid.NewGuid().ToString();
                string extension = Path.GetExtension(files[0].FileName);

                var oldFile = Path.Combine(upload, photoName);

                if (System.IO.File.Exists(oldFile))
                {
                    System.IO.File.Delete(oldFile);
                } // end if

                using (var fileStream = new FileStream(Path.Combine(upload, fileName + extension),
                FileMode.Create))
                {
                    files[0].CopyTo(fileStream);
                } // end using

                student.Photo = fileName + extension;
            } // end if
            else
            {
                student.Photo = photoName;
            } // end else

            try
            {
                _studentRepo.Edit(student);
            } // end try
            catch (Exception ex)
            {
                throw new Exception("Student record not saved.");
            } // end catch
            return RedirectToAction("Index");
        } // end method

        //Name : IActionResult Delete(string id)
        //Purpose : Displays the delete confirmation page for a specific student (Admin only)
        //Re-use : _studentRepo.Details()
        //Method Parameters : string id - the student number of the student to delete
        //Output Type : IActionResult - the Delete confirmation view
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Delete(string id)
        {
            ViewResult viewDetail = View();
            try
            {
                viewDetail = View(_studentRepo.Details(id));
            } // end try
            catch (Exception ex)
            {
                throw new Exception("Student detail not found");
            } // end catch
            return viewDetail;
        } // end method

        //Name : IActionResult Delete(Student student)
        //Purpose : Processes the deletion of a student record (Admin only)
        //Re-use : _studentRepo.Delete()
        //Method Parameters : Student student - the student object to delete (bound to specific properties)
        //Output Type : IActionResult - redirects to Index after successful deletion
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete([Bind("StudentNumber, FirstName, Surname, EnrollmentDate")] Student student)
        {
            try
            {
                _studentRepo.Delete(student);
            } // end try
            catch (Exception ex)
            {
                throw new Exception("Student could not be deleted");
            } // end catch

            return RedirectToAction(nameof(Index));
        } // end method
    } // end class
} // end namespace