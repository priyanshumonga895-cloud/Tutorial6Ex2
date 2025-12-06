using Microsoft.AspNetCore.Mvc;

namespace Tutorial6Ex2.Controllers
{
    public class StudentController : Controller
    {
        // GET: Student
        public IActionResult Index()
        {
            return View();
        }
    }
}
