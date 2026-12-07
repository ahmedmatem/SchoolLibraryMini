using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SchollLibraryMini.Web.Models.Books;
using SchoolLibraryMini.Services.Contracts;
using SchoolLibraryMini.Services.DTOs.Books;

namespace SchollLibraryMini.Web.Controllers
{
    public class BooksController : Controller
    {
        private readonly IBookService _bookService;
        private readonly IMapper _mapper;

        public BooksController(IBookService bookService, IMapper mapper)
        {
            _bookService = bookService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var vm = new BooksIndexViewModel()
            {
                Books = await _bookService.GetAll()
            };

            return View(vm);

        }

        [HttpGet]
        public IActionResult Create()
        {
            var vm = new BooksCreateViewModel();
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Create(BooksCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (await _bookService.IsbnExists(model.ISBN))
            {
                ModelState.AddModelError(
                    string.Empty, 
                    "Книгата с това ISBN вече съществува.");
                return View(model);
            }

            // Replace next code with AutoMapper mapping
            //var bookDto = new BooksCreateDto()
            //{
            //    Title = model.Title,
            //    AuthorName = model.AuthorName,
            //    TotalCopies = model.TotalCopies,
            //    PublicationYear = model.PublicationYear,
            //    ISBN = model.ISBN
            //};
            var bookDto = _mapper.Map<BooksCreateDto>(model);

            await _bookService.Create(bookDto);

            return RedirectToAction(nameof(Index));
        }
    }
}
