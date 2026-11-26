using Microsoft.AspNetCore.Mvc;
using SchollLibraryMini.Web.Models.Books;
using SchoolLibraryMini.Services.Contracts;

namespace SchollLibraryMini.Web.Controllers
{
    public class BooksController : Controller
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        public async Task<IActionResult> Index()
        {
            var vm = new BooksIndexViewModel()
            {
                Books = await _bookService.GetAll()
            };

            return View(vm);

        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(string title, string author)
        {
            await _bookService.Create(title, author);

            return RedirectToAction(nameof(Index));
        }
    }
}
