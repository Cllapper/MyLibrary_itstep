using MyLibrary.Models;

namespace MyLibrary.Services
{
    public class BookService
    {
        private static readonly List<Book> _books = new()
        {
            new Book { Id = 1, Title = "Кобзар", Author = "Тарас Шевченко", Genre = "Поезія", IsAvailable = true },
            new Book { Id = 2, Title = "Лісова пісня", Author = "Леся Українка", Genre = "Драма", IsAvailable = false },
            new Book { Id = 3, Title = "Захар Беркут", Author = "Іван Франко", Genre = "Історичний роман", IsAvailable = true },
            new Book { Id = 4, Title = "Тигролови", Author = "Іван Багряний", Genre = "Пригодницький роман", IsAvailable = true }
        };

        private static int _nextId = 5;

        public List<Book> GetAll() => _books;

        public Book? GetById(int id) => _books.FirstOrDefault(b => b.Id == id);

        public void Add(Book book)
        {
            book.Id = _nextId++;
            _books.Add(book);
        }

        public void Update(Book bookToUpdate)
        {
            var index = _books.FindIndex(b => b.Id == bookToUpdate.Id);
            if (index != -1)
            {
                _books[index] = bookToUpdate;
            }
        }

        public void Delete(int id)
        {
            var book = GetById(id);
            if (book != null)
            {
                _books.Remove(book);
            }
        }
    }
}
