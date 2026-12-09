using LinqModule.Data;
using LinqModule.Audit;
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


        Console.WriteLine("\nTask 1");
        Task1(db, "терапевт");

        Console.WriteLine("\nTask 2");
        Task2(db, 1996);

        Console.WriteLine("\nTask 3");
        Task3(db);

        Console.WriteLine("\nTask 4");
        Task4(db);

        Console.WriteLine("\nTask 5");
        Task5(db);

        Console.WriteLine("\nTask 6");
        Task6(db);

        Console.WriteLine("\nTask 7");
        Task7(db);

        Console.WriteLine("\nTask 8");
        Task8(db, 500);

        //ClinicAudit.Run(DatabaseConfig.Password);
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

    static void Task4(ClinicContext db)
    {
        var result = db.Doctors
            .Select(d => d.Name)
            .Concat(db.Patients.Select(p => p.Name))
            .ToList()
            .OrderBy(name => name.Split(' ')[0])
            .ThenBy(name => name.Split(' ')[1])
            .ThenBy(name => name.Split(' ').Length > 2
                ? name.Split(' ')[2] : "")
            .ToList();

        foreach (var name in result)
        {
            Console.WriteLine(name);
        }
    }


    static void Task5(ClinicContext db)
    {
        var result = db.Patients
            .Select(p => new
            {
                p.Name,
                FirstVisit = db.Appointments
                    .Where(a => a.PatientId == p.Id)
                    .Min(a => (DateTime?)a.AppointmentDate),

                LastVisit = db.Appointments
                    .Where(a => a.PatientId == p.Id)
                    .Max(a => (DateTime?)a.AppointmentDate)
            })
            .ToList();

        foreach (var item in result)
        {
            Console.WriteLine(
                $"{item.Name} - " +
                $"{item.FirstVisit?.ToString("dd.MM.yyyy") ?? "-"} - " +
                $"{item.LastVisit?.ToString("dd.MM.yyyy") ?? "-"}");
        }
    }

    static void Task6(ClinicContext db)
    {
        var result = db.Appointments
            .GroupBy(a => new
            {
                a.AppointmentDate.Year,
                a.AppointmentDate.Month
            })
            .Select(g => new
            {
                g.Key.Year,
                g.Key.Month,
                Count = g.Count(),
                Total = g.Sum(a => a.Cost)
            })
            .OrderByDescending(g => g.Total)
            .ToList();

        foreach (var item in result)
        {
            Console.WriteLine(
                $"{item.Month:D2}.{item.Year} - " +
                $"{item.Count} - {item.Total:F2}");
        }
    }

    static void Task7(ClinicContext db)
    {
        var visits = db.Appointments
            .Join(db.Doctors,
                a => a.DoctorId,
                d => d.Id,
                (a, d) => new
                {
                    a.PatientId,
                    d.Specialty
                });

        var result = db.Patients
            .Where(p =>
                visits.Any(v => v.PatientId == p.Id
                    && v.Specialty == "терапевт")
                &&
                visits.Any(v => v.PatientId == p.Id
                    && v.Specialty == "хірург")
                &&
                !visits.Any(v => v.PatientId == p.Id
                    && v.Specialty == "офтальмолог"))
            .ToList();

        foreach (var item in result)
        {
            Console.WriteLine(item.Name);
        }
    }

    static void Task8(ClinicContext db, decimal price)
    {
        var visits = db.Appointments
            .Where(a => a.Cost > price)
            .ToList();

        var total = visits.Sum(a => a.Cost);

        var result = string.Join("; ",
            visits.Select(a => $"Візит {a.Id}: {a.Cost:F2}"));

        Console.WriteLine($"{result}; Сума: {total:F2}");
    }
}