using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchollLibraryMini.Web.Models.Books;
using SchoolLibraryMini.Services.Contracts;
using SchoolLibraryMini.Services.DTOs.Books;

namespace SchollLibraryMini.Web.Controllers
{
    [Authorize(Roles = "Librarian")]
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
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var vm = new BookIndexViewModel()
            {
                Books = await _bookService.GetAllAsync()
            };

            return View(vm);

        }

       
        [HttpGet]
        public IActionResult Create()
        {
            var vm = new BookCreateViewModel();
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Create(BookCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (await _bookService.IsbnExistsAsync(model.ISBN))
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
            var bookDto = _mapper.Map<BookCreateDto>(model);

            await _bookService.CreateAsync(bookDto);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Roles = "Librarian")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var book = await _bookService.GetByIdAsync(id);
            var vm = _mapper.Map<BookEditViewModel>(book);

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Guid id, BookEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var bookDto = _mapper.Map<BookEditDto>(model);
            if(!await _bookService.UpdateAsync(id, bookDto))
            {
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _bookService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
