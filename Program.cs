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
