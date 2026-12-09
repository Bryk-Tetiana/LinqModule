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
        //Task3(db);
        //Task4(db);
        Task5(db);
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




}