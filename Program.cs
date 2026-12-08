using LinqModule.Data;

class Program
{
    static void Main()
    {
        Console.Write("Enter PostgreSQL password: ");
        DatabaseConfig.Password = Console.ReadLine() ?? "";

        using var library = DatabaseConfig.GetLibraryContext();
        using var shop = DatabaseConfig.GetOnlineShopContext();
        using var university = DatabaseConfig.GetUniversityContext();
        using var clinic = DatabaseConfig.GetClinicContext();

        Console.WriteLine("Library: " + library.Database.CanConnect());
        Console.WriteLine("Online Shop: " + shop.Database.CanConnect());
        Console.WriteLine("University: " + university.Database.CanConnect());
        Console.WriteLine("Clinic: " + clinic.Database.CanConnect());
    }
}