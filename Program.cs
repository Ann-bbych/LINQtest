using LINQtest.Clinic;

using ClinicContext clinic = new ClinicContext();

// 1
GetDoctors(clinic, "терапевт");

// 2
Dictionary<int, int> visits = GetPatientVisits(clinic, 1996);

foreach (KeyValuePair<int, int> p in visits)
{
    Console.WriteLine($"Patient ID: {p.Key}, Visits: {p.Value}");
}

// 3
GetDoctorStats(clinic);

// 4
GetAllNames(clinic);

// 5
GetVisitDates(clinic);

// 6
GetMonthlyStats(clinic);


void GetDoctors(ClinicContext clinic, string specialty)
{
    var result = clinic.doctors
        .Where(d => d.specialty == specialty)
        .Select(d => new
        {
            d.name,
            count = clinic.appointments
                .Where(a => a.doctor_id == d.id)
                .Select(a => a.patient_id)
                .Distinct()
                .Count()
        })
        .OrderByDescending(d => d.count)
        .ThenBy(d => d.name);

    foreach (var d in result)
    {
        Console.WriteLine($"{d.name}: {d.count}");
    }
}

Dictionary<int, int> GetPatientVisits(ClinicContext clinic, int year)
{
    return clinic.patients
        .Where(p => p.birth_year > year)
        .Select(p => new
        {
            p.id,
            count = clinic.appointments
                .Count(a => a.patient_id == p.id)
        })
        .ToDictionary(p => p.id, p => p.count);
}

void GetDoctorStats(ClinicContext clinic)
{
    var result = clinic.doctors
        .Select(d => new
        {
            d.name,
            sum = clinic.appointments
                .Where(a => a.doctor_id == d.id)
                .Sum(a => a.cost),
            avg = clinic.appointments
                .Where(a => a.doctor_id == d.id)
                .Average(a => a.cost),
            min = clinic.appointments
                .Where(a => a.doctor_id == d.id)
                .Min(a => a.cost),
            max = clinic.appointments
                .Where(a => a.doctor_id == d.id)
                .Max(a => a.cost)
        });

    foreach (var d in result)
    {
        Console.WriteLine($"{d.name}: Sum = {d.sum:F2}, " +
            $"Avg = {d.avg?.ToString("F2") ?? "-"}, " +
            $"Min = {d.min?.ToString("F2") ?? "-"}, " +
            $"Max = {d.max?.ToString("F2") ?? "-"}");
    }
}

void GetAllNames(ClinicContext clinic)
{
    IEnumerable<string> result = clinic.doctors
        .Select(d => d.name)
        .Concat(clinic.patients
            .Select(p => p.name))
        .AsEnumerable()
        .OrderBy(name => name, StringComparer.Create(
            new System.Globalization.CultureInfo("uk-UA"), false));

    foreach (string name in result)
    {
        Console.WriteLine(name);
    }
}

void GetVisitDates(ClinicContext clinic)
{
    var result = clinic.patients
        .Select(p => new
        {
            p.id,
            p.name,
            first = clinic.appointments
                .Where(a => a.patient_id == p.id)
                .Min(a => (DateTime?)a.appointment_date),
            last = clinic.appointments
                .Where(a => a.patient_id == p.id)
                .Max(a => (DateTime?)a.appointment_date)
        });

    foreach (var p in result)
    {
        Console.WriteLine($"{p.id}: {p.name}: " +
            $"{p.first?.ToString("dd.MM.yyyy") ?? "-"}, " +
            $"{p.last?.ToString("dd.MM.yyyy") ?? "-"}");
    }
}

void GetMonthlyStats(ClinicContext clinic)
{
    var result = clinic.appointments
        .GroupBy(a => new
        {
            a.appointment_date.Year,
            a.appointment_date.Month
        })
        .Select(g => new
        {
            g.Key.Year,
            g.Key.Month,
            count = g.Count(),
            total = g.Sum(a => a.cost)
        })
        .OrderByDescending(g => g.total);

    foreach (var g in result)
    {
        Console.WriteLine($"{g.Month:D2}.{g.Year}: " +
            $"Count = {g.count}, Total = {g.total:F2}");
    }
}
