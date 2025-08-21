using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyLibrary.Models;
using MyLibrary.Services;

namespace MyLibrary.Pages.Books
{
    public class CreateModel : PageModel
    {
        private readonly BookService _service;

        [BindProperty]
        public Book Book { get; set; } = new();

        public CreateModel(BookService service)
        {
            _service = service;
        }

        public void OnGet() { }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _service.Add(Book);
            return RedirectToPage("./Index");
        }
    }
}
