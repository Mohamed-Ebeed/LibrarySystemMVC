using Microsoft.AspNetCore.Mvc;

namespace LibrarySystem.PL.Controllers
{
    // https://localhost:xxxx/Authors  =>  https://localhost:xxxx/Authors/Index
    public class AuthorsController : Controller
    {
        private const int PageSize = 10;
        private readonly IAuthorService _authorService;

        public AuthorsController(IAuthorService authorService)
        {
            _authorService = authorService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int pageIndex = 1)
        {
            var result = await _authorService.GetAllAsync(pageIndex, PageSize);

            if (!result.Succeeded || result.Data is null)
                return Problem(result.Error);

            return View(result.Data);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Author author)
        {
            if (!ModelState.IsValid)
                return View(author);

            var result = await _authorService.CreateAsync(author);

            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, result.Error!);
                return View(author);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(int? id)
            => await AuthorControllerHandlerAsync(id, nameof(Details));

        // one method for the GET actions that need an author by id
        private async Task<IActionResult> AuthorControllerHandlerAsync(int? id, string viewName)
        {
            if (!id.HasValue)
                return BadRequest();

            var result = await _authorService.GetByIdAsync(id.Value);

            if (!result.Succeeded || result.Data is null)
                return NotFound();

            return View(viewName, result.Data);
        }
    }
}
