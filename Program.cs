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


        //Task1(db, "терапевт");
        //Task2(db, 1996);
        Task3(db);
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


    static void Task2(ClinicContext db, int year)
    {
        var result = db.Patients
            .Where(p => p.BirthYear > year)
            .Select(p => new
            {
                p.Id,
                p.Name,
                Visits = db.Appointments
                    .Count(a => a.PatientId == p.Id)
            })
            .ToDictionary(p => p.Id, p => new { p.Name, p.Visits });

        foreach (var item in result)
        {
            Console.WriteLine($"{item.Value.Name} - {item.Value.Visits}");
        }
    }

    static void Task3(ClinicContext db)
    {
        var result = db.Doctors
            .Select(d => new
            {
                d.Name,
                Sum = db.Appointments
                    .Where(a => a.DoctorId == d.Id)
                    .Sum(a => a.Cost),

                Avg = db.Appointments
                    .Where(a => a.DoctorId == d.Id)
                    .Average(a => a.Cost),

                Min = db.Appointments
                    .Where(a => a.DoctorId == d.Id)
                    .Min(a => a.Cost),

                Max = db.Appointments
                    .Where(a => a.DoctorId == d.Id)
                    .Max(a => a.Cost)
            })
            .ToList();

        foreach (var item in result)
        {
            Console.WriteLine(
                $"{item.Name}: " +
                $"Sum = {item.Sum:F2}, " +
                $"Avg = {item.Avg?.ToString("F2") ?? "-"}, " +
                $"Min = {item.Min?.ToString("F2") ?? "-"}, " +
                $"Max = {item.Max?.ToString("F2") ?? "-"}");
        }
    }



}