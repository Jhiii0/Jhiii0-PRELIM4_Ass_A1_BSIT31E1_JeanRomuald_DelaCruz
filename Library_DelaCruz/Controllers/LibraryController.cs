using Microsoft.AspNetCore.Mvc;
using Library_DelaCruz.Services;

namespace LibraryManagementSystem.Controllers
{
    public class LibraryController : Controller
    {
        public IActionResult Index()
        {
            var books = LibraryService.GetAllBooks();
            {
                return View(books);
            }
        }
    }
}