using AspTask2.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using static System.Net.WebRequestMethods;

namespace AspTask2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly static List<Book> _books = new List<Book>
        {
             new Book
            {
                Id = 1,
                Title = "Clean Code",
                Author = "Robert Martin",
                Category = "Programming",
                Price = 45,
                Stock = 10,
                PageCount = 464,
                PublishedYear = 2008,
                IsAvailable = true
            },

            new Book
            {
                Id = 2,
                Title = "The Pragmatic Programmer",
                Author = "Andrew Hunt",
                Category = "Programming",
                Price = 55,
                Stock = 5,
                PageCount = 352,
                PublishedYear = 1999,
                IsAvailable = true
            },

            new Book
            {
                Id = 3,
                Title = "Harry Potter",
                Author = "J.K Rowling",
                Category = "Fantasy",
                Price = 30,
                Stock = 0,
                PageCount = 500,
                PublishedYear = 1997,
                IsAvailable = false
            },

            new Book
            {
                Id = 4,
                Title = "Atomic Habits",
                Author = "James Clear",
                Category = "Self Development",
                Price = 25,
                Stock = 20,
                PageCount = 320,
                PublishedYear = 2018,
                IsAvailable = true
            },

            new Book
            {
                Id = 5,
                Title = "C# Programming",
                Author = "John Sharp",
                Category = "Programming",
                Price = 60,
                Stock = 8,
                PageCount = 700,
                PublishedYear = 2021,
                IsAvailable = true
            },

            new Book
            {
                Id = 6,
                Title = "1984",
                Author = "George Orwell",
                Category = "Novel",
                Price = 20,
                Stock = 15,
                PageCount = 328,
                PublishedYear = 1949,
                IsAvailable = true
            },
        };


        // 1) GET /api/books — bütün kitabları qaytarsın.

        [HttpGet]
        public ActionResult<List<Book>> GetAll()
        {
            var books = _books;
            return Ok(books);
        }

        // 2) GET /api/books/{id} — ID-yə görə kitabı qaytarsın.

        [HttpGet("{id}")]
        public ActionResult<Book> GetById(int id)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            if (book == null)
            {
                return NotFound();
            }
            return Ok(book);
        }

        // 3) POST /api/books — yeni kitab əlavə etsin və ID-ni avtomatik yaratsın.

        [HttpPost]
        public ActionResult<Book> Create(Book book)
        {
            if (string.IsNullOrEmpty(book.Title))
            {
                return BadRequest("Book title is required.");
            }

            if (string.IsNullOrWhiteSpace(book.Author))
            {
                return BadRequest("Author cannot be empty");
            }


            if (string.IsNullOrWhiteSpace(book.Category))
            {
                return BadRequest("Category cannot be empty");
            }


            if (book.Price <= 0)
            {
                return BadRequest("Price must be greater than 0");
            }


            if (book.Stock < 0)
            {
                return BadRequest("Stock cannot be negative");
            }


            if (book.PageCount <= 0)
            {
                return BadRequest("PageCount must be greater than 0");
            }

            var lastId = _books
               .OrderByDescending(b => b.Id)
               .FirstOrDefault()?.Id;


            book.Id = lastId.GetValueOrDefault() + 1;


            _books.Add(book);


            return CreatedAtAction(
                nameof(GetById),
                new { id = book.Id },
                book
                );
        }


        // 4) PUT /api/books/{id} — kitabın bütün məlumatlarını yeniləsin.

        [HttpPut("{id}")]
        public IActionResult Update(int id, Book updatedBook)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);

            if (book == null)
            {
                return NotFound();
            }


            book.Title = updatedBook.Title;
            book.Author = updatedBook.Author;
            book.Category = updatedBook.Category;
            book.Price = updatedBook.Price;
            book.Stock = updatedBook.Stock;
            book.PageCount = updatedBook.PageCount;
            book.PublishedYear = updatedBook.PublishedYear;
            book.IsAvailable = updatedBook.IsAvailable;

            return Ok(book);
        }

        // 5) PATCH /api/books/{id}/stock?stock=10 — kitabın stokunu yeniləsin.


        [HttpPatch("{id}/stock")]

        public IActionResult UpdateStock(int id, [FromQuery] int stock)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            if (book == null)
            {
                return NotFound();
            }
            if (stock < 0)
            {
                return BadRequest("Stock cannot be negative");
            }

            book.Stock = stock;
            return Ok(book);
        }



        // 6) DELETE /api/books/{id} — kitabı silsin.


        [HttpDelete("{id}")]

        public IActionResult Delete(int id)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            if (book == null)
            {
                return NotFound();
            }
            _books.Remove(book);
            return Ok();
        }


        // 7) GET /api/books/search?title=code — kitab adına görə axtarış etsin.
        [HttpGet("search")]
        public IActionResult Search(string title)
        {
            var book = _books.Where(b => b.Title.Contains(title, StringComparison.OrdinalIgnoreCase)).ToList();
            return Ok(book);
        }


        // 8) GET /api/books/author?name=Martin — müəllifə görə axtarış etsin.
        [HttpGet("author")]
        public IActionResult GetByAuthor(string name)
        {
            var books = _books.Where(b => b.Author.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();
            return Ok(books);
        }


        // 9) GET /api/books/category/{category} — kateqoriyaya görə filtrləsin.
        [HttpGet("category/{category}")]
        public IActionResult GetByCategory(string category)
        {
            var books = _books.Where(b => b.Category == category).ToList();
            return Ok(books);
        }

        // 10) GET /api/books/filter? minPrice = 20 & maxPrice = 100 — qiymət aralığına görə filtrləsin.
        [HttpGet("filter")]
        public IActionResult Filter([FromQuery] decimal? minPrice, [FromQuery] decimal? maxPrice)
        {

            var books = _books
        .Where(b => b.Price >= minPrice && b.Price <= maxPrice)
        .ToList();

            return Ok(books.ToList());
        }

        // 11) GET /api/books/available — stokda olan və aktiv kitabları qaytarsın.
        [HttpGet("available")]
        public IActionResult GetAvailable()
        {
            var books = _books.Where(b => b.IsAvailable && b.Stock > 0).ToList();
            return Ok(books);
        }

        // 12) GET /api/books/year/{year} — nəşr ilinə görə filtrləsin.

        [HttpGet("year/{year}")]
        public IActionResult GetByYear(int year)
        {
            var books = _books.Where(b => b.PublishedYear == year).ToList();
            return Ok(books);
        }

        // 13) GET /api/books/sorted?direction=asc — qiymətə görə sıralasın.

        [HttpGet("sorted")]
        public ActionResult<List<Book>> Sorted([FromQuery] string direction)
        {
            IEnumerable<Book> books = _books;

            if (direction.Equals("asc", StringComparison.OrdinalIgnoreCase))
            {
                books = books.OrderBy(b => b.Price);
            }
            else if (direction.Equals("desc", StringComparison.OrdinalIgnoreCase))
            {
                books = books.OrderByDescending(b => b.Price);
            }
            else
            {
                return BadRequest(new
                {
                    message = "Direction must be 'asc' or 'desc'"
                });
            }

            return Ok(books);
        }

        // 14) GET /api/books/statistics — ümumi kitab sayı, stok, orta, minimum və maksimum qiyməti qaytarsın.

        [HttpGet("statistics")]
        public IActionResult Statistics()
        {
            var totalBooks = _books.Count;
            var totalStock = _books.Sum(b => b.Stock);
            var averagePrice = _books.Average(b => b.Price);
            var minPrice = _books.Min(b => b.Price);
            var maxPrice = _books.Max(b => b.Price);


            var statistics = new
            {
                TotalBooks = totalBooks,
                TotalStock = totalStock,
                AveragePrice = averagePrice,
                MinPrice = minPrice,
                MaxPrice = maxPrice
            };
            return Ok(statistics);
        }



    }
}