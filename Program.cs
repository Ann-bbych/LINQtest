using LINQtest.Clinic;

using ClinicContext clinic = new ClinicContext();

// 1
GetDoctors(clinic, "терапевт");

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

