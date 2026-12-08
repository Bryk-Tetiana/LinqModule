using LinqModule.Data;
using System.Linq;

namespace LinqModule
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter PostgreSQL password: ");
            DatabaseConfig.Password = Console.ReadLine() ?? "";

            using var db = DatabaseConfig.GetLibraryContext();

            //Task1(db, 500);
            //Task2(db, "Horror");
            //Task3(db, "Horror", 650);
            //Task4(db, "Horror");
            //Task5(db, 400);
            //Task6(db, "Horror", 1);
            //Task7(db, "Horror");
            //Task8(db, "Horror");
            //Task9(db, "Horror", 650);
            //Task9(db, "Horror", 500);
            //Task10(db);
            //Task11(db);
            //Task12(db, 2);
            Task13(db);
        }

        static void Task1(LibraryContext db, decimal minPrice)
        {
            var result = db.Books
                .Where(b => b.Price > minPrice)
                .ToList();

            foreach (var book in result)
            {
                Console.WriteLine($"{book.Title} - {book.Price}");
            }
        }

        static void Task2(LibraryContext db, string genre)
        { 
            var result = db.Books
                .Where(b=> b.Genre == genre)
                .ToList();
            foreach (var book in result)
            {
                Console.WriteLine($"{book.Title} - {book.Genre}");
            }
        }

        static void Task3(LibraryContext db, string genre, decimal minPrice)
        {
            var result = db.Books
                .Where(b => b.Genre == genre && b.Price > minPrice)
                .ToList();

            foreach(var book in result)
            {
                Console.WriteLine($"{book.Title} - {book.Genre} - {book.Price}");
            }
        }

        static void Task4(LibraryContext db, string genre)
        {
            var result = db.Books
                .Where(b => b.Genre == genre)
                .Select(b => new { b.Title, b.Year })
                .ToList();

            foreach( var book in result)
            {
                Console.WriteLine($"{book.Title} - {book.Year}");
            }
        }

        static void Task5(LibraryContext db, decimal minPrice)
        {
            var result = db.Books
                .Where(b => b.Price > minPrice)
                .OrderByDescending(b => b.Price)
                .Select(b => new {b.Title, b.Price })
                .ToList();

            foreach (var book in result)
            {
                Console.WriteLine($"{book.Title} - {book.Price}");
            }
        }

        static void Task6(LibraryContext db, string genre, int n)
        {
            var result = db.Books
                .Where(b => b.Genre == genre)
                .OrderByDescending(b => b.Price)
                .Take(n)
                .Select(b => new { b.Title, b.Price })
                .ToList();
            foreach (var book in result)
            {
                Console.WriteLine($"{book.Title} - {book.Price}");
            }
        }

        static void Task7(LibraryContext db, string genre)
        {
            var result = db.Books
                .Count(b => b.Genre == genre);

            Console.WriteLine(result);

        }

        static void Task8(LibraryContext db, string genre)
        {
            var r_count = db.Books
                .Count(b => b.Genre == genre);
            var r_sum = db.Books
                .Where(b => b.Genre == genre)
                .Sum(b => b.Price);
            var r_avg = db.Books
                .Where(b => b.Genre == genre)
                .Average(b => b.Price);
            var r_min = db.Books
                .Where(b => b.Genre == genre)
                .Min(b => b.Price);
            var r_max = db.Books
                .Where(b => b.Genre == genre)
                .Max(b => b.Price);

            Console.WriteLine($" Count: {r_count}");
            Console.WriteLine($" Sum: {r_sum}");
            Console.WriteLine($" Average: {r_avg}");
            Console.WriteLine($" Min: {r_min}");
            Console.WriteLine($" Max: {r_max}");
        }

        static void Task9(LibraryContext db,string genre, decimal  price)
        {
            var result1 = db.Books
                .Any(b => b.Genre == genre && b.Price > price);
            Console.WriteLine($" 1. {result1}");

            var result2 = db.Books
             .Where(b => b.Genre == genre)
             .All(b => b.Price > price);
            Console.WriteLine($" 2. {result2}");
        }

        static void Task10(LibraryContext db)
        {

            var result = db.Books
                .Select(b => b.Genre)
                .Distinct()
                .OrderBy(b => b)
                .ToList();

            foreach (var b in result)
            {
                Console.WriteLine(b);
            }

        }

        static void Task11( LibraryContext db)
        {
            var result = db.Books
                .GroupBy(b =>b.Genre)
                .Select( g =>new
                {
                    Genre = g.Key,
                    Count = g.Count(),
                    Avg = g.Average(b => b.Price)
                })
                .ToList();

            foreach(var g in result)
            {
                Console.WriteLine($"Name: {g.Genre} - Count: {g.Count} - AvgPrice: {g.Avg}");
            }
        }

        static void Task12(LibraryContext db, int n)
        {
           var result = db.Books
                 .GroupBy(b => b.Genre)
                 .Where(g => g.Count() >= n)
                .Select(g => new
                {
                    Genre = g.Key,
                    Count = g.Count(),
                    Avg = g.Average(b => b.Price)
                })
                .OrderByDescending(g => g.Avg)
                .ToList();

            foreach (var g in result)
            {
                Console.WriteLine($"Name: {g.Genre} - Count: {g.Count} - AvgPrice: {g.Avg:F2}");
            }
        }

        static void Task13(LibraryContext db)
        {
            var result = db.Books
                .Join(
                db.Authors,
                b => b.AuthorId,
                a => a.Id,
                (b,a) => new
                {
                    b.Title,
                    b.Price,
                    a.Name,
                    a.Country
                })
                .ToList();

            foreach (var item in result)
            {
                Console.WriteLine($"{item.Title} - {item.Price} - {item.Name} -  {item.Country}");
            }
        }
    }
}