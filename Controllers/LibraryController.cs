using Microsoft.AspNetCore.Mvc;
using PRELIM_A2_BSIT31A1_HANS_VILLADIEGO.Models;

namespace PRELIM_A2_BSIT31A1_HANS_VILLADIEGO.Controllers
{
    public class LibraryController : Controller
    {
        private static Library _library;

        static LibraryController()
        {
            // Sample Authors
            var author1 = new Author { Name = "J.K. Rowling" };
            var author2 = new Author { Name = "George Orwell" };
            var author3 = new Author { Name = "Isaac Asimov" };
            var author4 = new Author { Name = "J.R.R. Tolkien" };
            var author5 = new Author { Name = "Agatha Christie" };

            // Sample Users
            var user1 = new User { Name = "Alice" };
            var user2 = new User { Name = "Bob" };
            var user3 = new User { Name = "Charlie" };

            // Sample Books
            var books = new List<Book>
{
            new Book { Title = "Harry Potter and the Sorcerer's Stone", Author = author1, Borrowedby = null, DatelastReturned = DateTime.Now },
            new Book { Title = "1984", Author = author2, Borrowedby = user1, DatelastReturned = DateTime.Now.AddDays(-2) },
            new Book { Title = "Foundation", Author = author3, Borrowedby = user2, DatelastReturned = DateTime.Now },

            new Book { Title = "Harry Potter and the Chamber of Secrets", Author = author1, Borrowedby = user3, DatelastReturned = DateTime.Now.AddDays(-5) },
            new Book { Title = "Animal Farm", Author = author2, Borrowedby = null, DatelastReturned = DateTime.Now.AddDays(-10) },
            new Book { Title = "I, Robot", Author = author3, Borrowedby = user1, DatelastReturned = DateTime.Now.AddDays(-1) },

            new Book { Title = "The Hobbit", Author = author4, Borrowedby = user2, DatelastReturned = DateTime.Now.AddDays(-3) },
            new Book { Title = "The Lord of the Rings", Author = author4, Borrowedby = null, DatelastReturned = DateTime.Now.AddDays(-7) },
            new Book { Title = "Murder on the Orient Express", Author = author5, Borrowedby = user3, DatelastReturned = DateTime.Now.AddDays(-4) },

            new Book { Title = "The Silmarillion", Author = author4, Borrowedby = null, DatelastReturned = DateTime.Now.AddDays(-8) },
            new Book { Title = "And Then There Were None", Author = author5, Borrowedby = user2, DatelastReturned = DateTime.Now.AddDays(-6) },
            new Book { Title = "The Caves of Steel", Author = author3, Borrowedby = user1, DatelastReturned = DateTime.Now.AddDays(-2) }
};


            _library = new Library
            {
                Authors = new List<Author> { author1, author2, author3 },
                Users = new List<User> { user1, user2 },
                Books = books
            };
        }

        public IActionResult Index()
        {
            return View(_library);
        }
    }
}
