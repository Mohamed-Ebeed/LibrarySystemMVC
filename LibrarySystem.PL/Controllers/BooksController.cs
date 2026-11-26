using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySystem.PL.Controllers
{
    public class BooksController : Controller
    {
        private const int PageSize = 10;
        private readonly IBookService _bookService;
        private readonly IMapper _mapper;

        public BooksController(IBookService bookService, IMapper mapper)
        {
            _bookService = bookService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? searchValue, int pageIndex = 1)
        {
            var result = await _bookService.GetAllAsync(searchValue, pageIndex, PageSize);

            if (!result.Succeeded || result.Data is null)
                return Problem(result.Error);

            var books = _mapper.Map<IEnumerable<BookViewModel>>(result.Data);
            var model = PaginatedList<BookViewModel>.Create(books, result.Data.TotalCount, result.Data.PageIndex, PageSize);

            return View(model);
        }
    }
}
