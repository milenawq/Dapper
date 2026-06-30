using Dapper;
using Microsoft.Data.SqlClient;

namespace Dapper
{
    public class Program
    {
        static string connectionString = @"Server=(localdb)\mssqllocaldb;Database=LibraryDb;Trusted_Connection=True;";

        static void Main(string[] args)
        {
            CreateTables();
            SeedData();

            GetBooksByAuthor("Anna Sheri");

            DeleteCheapestBookByCategory("Detective");

            IncreaseAllBooksPriceByFivePercent();

            GetBooksByPriceRange(50, 100);

            GetBooksCountByAuthors();
        }

        static void CreateTables()
        {
            using SqlConnection connection = new SqlConnection(connectionString);

            string sql = """
            DROP TABLE IF EXISTS Books;
            DROP TABLE IF EXISTS Authors;
            DROP TABLE IF EXISTS Categories;

            CREATE TABLE Authors
            (
                Id INT PRIMARY KEY IDENTITY,
                Name NVARCHAR(100) NOT NULL
            );

            CREATE TABLE Categories
            (
                Id INT PRIMARY KEY IDENTITY,
                Name NVARCHAR(100) NOT NULL
            );

            CREATE TABLE Books
            (
                Id INT PRIMARY KEY IDENTITY,
                Title NVARCHAR(100) NOT NULL,
                AuthorId INT NOT NULL,
                CategoryId INT NOT NULL,
                Price DECIMAL(18,2) NOT NULL,
                PublishedDate DATE NOT NULL,

                FOREIGN KEY (AuthorId) REFERENCES Authors(Id),
                FOREIGN KEY (CategoryId) REFERENCES Categories(Id)
            );
            """;

            connection.Execute(sql);
        }

        static void SeedData()
        {
            using SqlConnection connection = new SqlConnection(connectionString);

            string sql = """
            INSERT INTO Authors(Name) VALUES
            ('Anna Sheri'),
            ('Megan Miranda'),
            ('Helen Phillips');

            INSERT INTO Categories(Name) VALUES
            ('Artistic'),
            ('Adventure'),
            ('Detective');

            INSERT INTO Books(Title, AuthorId, CategoryId, Price, PublishedDate) VALUES
            ('The Night Ship', 1, 1, 70, '2022-09-12'),
            ('The Only Survivors', 2, 2, 59, '2021-07-24'),
            ('The Need', 3, 3, 95, '2019-06-11'),
            ('The Last House Guest', 2, 2, 45, '2020-05-18');
            """;

            connection.Execute(sql);
        }

        static void GetBooksByAuthor(string authorName)
        {
            using SqlConnection connection = new SqlConnection(connectionString);

            string sql = """
            SELECT 
                b.Title,
                a.Name AS AuthorName,
                c.Name AS CategoryName,
                b.Price,
                b.PublishedDate
            FROM Books b
            JOIN Authors a ON b.AuthorId = a.Id
            JOIN Categories c ON b.CategoryId = c.Id
            WHERE a.Name = @AuthorName;
            """;

            var books = connection.Query(sql, new { AuthorName = authorName });

            Console.WriteLine("Книги автора:");

            foreach (var book in books)
            {
                Console.WriteLine($"{book.Title}, {book.AuthorName}, {book.CategoryName}, {book.Price}, {book.PublishedDate:d}");
            }
        }

        static void DeleteCheapestBookByCategory(string categoryName)
        {
            using SqlConnection connection = new SqlConnection(connectionString);

            string sql = """
            DELETE FROM Books
            WHERE Id = (
                SELECT TOP 1 b.Id
                FROM Books b
                JOIN Categories c ON b.CategoryId = c.Id
                WHERE c.Name = @CategoryName
                ORDER BY b.Price ASC
            );
            """;

            int rows = connection.Execute(sql, new { CategoryName = categoryName });

            Console.WriteLine($"Видалено книг: {rows}");
        }


        static void IncreaseAllBooksPriceByFivePercent()
        {
            using SqlConnection connection = new SqlConnection(connectionString);

            string sql = """
            UPDATE Books
            SET Price = Price * 1.05;
            """;

            int rows = connection.Execute(sql);

            Console.WriteLine($"Оновлено книг: {rows}");
        }

        static void GetBooksByPriceRange(decimal minPrice, decimal maxPrice)
        {
            using SqlConnection connection = new SqlConnection(connectionString);

            string sql = """
            SELECT *
            FROM Books
            WHERE Price BETWEEN @MinPrice AND @MaxPrice;
            """;

            var books = connection.Query<Book>(sql, new
            {
                MinPrice = minPrice,
                MaxPrice = maxPrice
            });

            Console.WriteLine($"Книги від {minPrice} до {maxPrice}:");

            foreach (var book in books)
            {
                Console.WriteLine($"{book.Id}. {book.Title} - {book.Price}");
            }
        }

        static void GetBooksCountByAuthors()
        {
            using SqlConnection connection = new SqlConnection(connectionString);

            string sql = """
            SELECT 
                a.Id AS AuthorId,
                a.Name AS AuthorName,
                COUNT(b.Id) AS BooksCount
            FROM Authors a
            LEFT JOIN Books b ON a.Id = b.AuthorId
            GROUP BY a.Id, a.Name;
            """;

            var result = connection.Query(sql);

            Console.WriteLine("Кількість книг кожного автора:");

            foreach (var item in result)
            {
                Console.WriteLine($"{item.AuthorId}. {item.AuthorName} - {item.BooksCount}");
            }
        }
    }

    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int AuthorId { get; set; }
        public int CategoryId { get; set; }
        public decimal Price { get; set; }
        public DateTime PublishedDate { get; set; }

    }
}
