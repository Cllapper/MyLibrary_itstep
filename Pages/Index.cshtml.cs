using Microsoft.AspNetCore.Mvc.RazorPages;
using MyLibrary.Services;

namespace MyLibrary.Pages
{
    public class IndexModel : PageModel
    {
        private readonly BookService _service;

        public int TotalBooks { get; set; }
        public int AvailableBooks { get; set; }
        public int UnavailableBooks { get; set; }

        public IndexModel(BookService service)
        {
            _service = service;
        }

        public void OnGet()
        {
            var books = _service.GetAll();
            TotalBooks = books.Count;
            AvailableBooks = books.Count(b => b.IsAvailable);
            UnavailableBooks = TotalBooks - AvailableBooks;
        }
    }
}
