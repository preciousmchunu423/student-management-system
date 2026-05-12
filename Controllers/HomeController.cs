// Programmer name : Mchunu P, Mdolo K, Jokazi N, Mochai L
// Student nr : 222078878, 223088602, 223060076, 222046558
// Purpose : Controller that handles home page, privacy, database seeding, and displays user login information

using ASPNETCore_DB.Data;
using ASPNETCore_DB.Interfaces;
using ASPNETCore_DB.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;


namespace ASPNETCore_DB.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly SQLiteDBContext _context;
        private readonly IDBInitializer _seedDatabase;
        private readonly UserManager<IdentityUser> _userManager;

        //Name : HomeController(ILogger<HomeController> logger, SQLiteDBContext context, IDBInitializer seedDatabase, UserManager<IdentityUser> userManager)
        //Purpose : Constructor that initializes logging, database context, database initializer, and user manager
        //Re-use : None
        //Method Parameters : ILogger<HomeController> logger - logging service
        //                    SQLiteDBContext context - database context for SQLite
        //                    IDBInitializer seedDatabase - service for database seeding
        //                    UserManager<IdentityUser> userManager - service for user management
        //Output Type : None
        public HomeController(ILogger<HomeController> logger, SQLiteDBContext context, IDBInitializer seedDatabase, UserManager<IdentityUser> userManager)
        {
            _logger = logger;
            _context = context;
            _seedDatabase = seedDatabase;
            _userManager = userManager;

        } // end method

        //Name : IActionResult Index()
        //Purpose : Displays the home page with logged-in user information (User ID, Name, Role)
        //Re-use : _userManager.GetUserId(), _userManager.GetUserName(), User.IsInRole()
        //Method Parameters : None
        //Output Type : IActionResult - the Index view with user information in ViewData
        public IActionResult Index()
        {
            ViewData["UserID"] = _userManager.GetUserId(this.User);
            ViewData["UserName"] = _userManager.GetUserName(this.User);

            if (this.User.IsInRole("Admin"))
            {
                ViewData["UserRole"] = "Admin";
            } // end if
            if (this.User.IsInRole("User"))
            {
                ViewData["UserRole"] = "User";
            } // end if

            return View();
        } // end method

        //Name : IActionResult SeedDatabase()
        //Purpose : Seeds the database with initial student data
        //Re-use : None (seed code is commented out)
        //Method Parameters : None
        //Output Type : IActionResult - the SeedDatabase view with feedback message
        public IActionResult SeedDatabase()
        {
            //_seedDatabase.Initialize(_context);
            ViewBag.SeedDbFeedback = "Database created and Student Table populated with Data. Check Database folder.";
            return View("SeedDatabase");
        } // end method

        //Name : IActionResult Privacy()
        //Purpose : Displays the privacy policy page
        //Re-use : None
        //Method Parameters : None
        //Output Type : IActionResult - the Privacy view
        public IActionResult Privacy()
        {
            return View();
        } // end method

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        //Name : IActionResult Error()
        //Purpose : Displays the error page when an unhandled exception occurs
        //Re-use : None
        //Method Parameters : None
        //Output Type : IActionResult - the Error view with request ID
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        } // end method
    } // end class
} // end namespace