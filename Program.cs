using LinqModule.Data;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        Console.Write("Enter PostgreSQL password: ");
        DatabaseConfig.Password = Console.ReadLine() ?? "";

        using var db = DatabaseConfig.GetClinicContext();

        Console.WriteLine(db.Database.CanConnect());


        Task1(db, "терапевт");
    }

    static void Task1(ClinicContext db, string specialty)
    {
        var result = db.Doctors
            .Where(d => d.Specialty == specialty)
            .Select(d => new
            {
                d.Name,
                PatientCount = db.Appointments
                    .Where(a => a.DoctorId == d.Id)
                    .Select(a => a.PatientId)
                    .Distinct()
                    .Count()
            })
            .OrderByDescending(d => d.PatientCount)
            .ThenBy(d => d.Name)
            .ToList();

        foreach (var item in result)
        {
            Console.WriteLine($"{item.Name} - {item.PatientCount}");
        }
    }




}