using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyLibrary.Models;
using MyLibrary.Services;

namespace MyLibrary.Pages.Books
{
    public class EditModel : PageModel
    {
        private readonly BookService _service;

        [BindProperty]
        public Book Book { get; set; }

        public EditModel(BookService service)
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

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _service.Update(Book);
            return RedirectToPage("./Index");
        }
    }
}
