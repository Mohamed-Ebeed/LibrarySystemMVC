using Microsoft.AspNetCore.Mvc;

namespace LibrarySystem.PL.Controllers
{
    // https://localhost:xxxx/Authors  =>  https://localhost:xxxx/Authors/Index
    public class AuthorsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
