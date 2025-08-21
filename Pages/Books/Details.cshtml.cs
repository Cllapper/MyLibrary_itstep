using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyLibrary.Models;
using MyLibrary.Services;

namespace MyLibrary.Pages.Books
{
    public class DetailsModel : PageModel
    {
        private readonly BookService _service;

        public Book Book { get; set; }

        public DetailsModel(BookService service)
        {
            _service = service;
        }

        public IActionResult OnGet(int id)
        {
            var book = _service.GetById(id);
            if (book == null)
            {
                return NotFound();
            }
            Book = book;
            return Page();
        }
    }
}
