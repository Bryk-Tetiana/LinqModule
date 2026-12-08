using LinqModule.Data;
using Microsoft.EntityFrameworkCore;

namespace LinqModule
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter PostgreSQL password: ");
            DatabaseConfig.Password = Console.ReadLine() ?? "";

            using var library = DatabaseConfig.GetLibraryContext();
            using var shop = DatabaseConfig.GetOnlineShopContext();
            using var university = DatabaseConfig.GetUniversityContext();
            using var clinic = DatabaseConfig.GetClinicContext();

            Console.WriteLine("Library: " +
                library.Database.CanConnect());

            Console.WriteLine("Online shop: " +
                shop.Database.CanConnect());

            Console.WriteLine("University: " +
                university.Database.CanConnect());

            Console.WriteLine("Clinic: " +
                clinic.Database.CanConnect());
        }
    }
}