using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using MyLibrary.Models;
using MyLibrary.Services;

namespace MyLibrary.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly BookService _service;

        public List<Book> Books { get; set; } = new();
        public SelectList Genres { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? BookGenre { get; set; }


        public IndexModel(BookService service)
        {
            _service = service;
        }

        public void OnGet()
        {
            var allBooks = _service.GetAll();

            var genres = allBooks.Select(b => b.Genre).Distinct().ToList();
            Genres = new SelectList(genres);

            var booksQuery = allBooks;

            if (!string.IsNullOrEmpty(SearchTerm))
            {
                booksQuery = booksQuery.Where(b =>
                    b.Title.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                    b.Author.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase)
                ).ToList();
            }

            if (!string.IsNullOrEmpty(BookGenre))
            {
                booksQuery = booksQuery.Where(b => b.Genre == BookGenre).ToList();
            }

            Books = booksQuery;
        }
    }
}
