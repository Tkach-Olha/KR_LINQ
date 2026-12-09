using System.Text;
using KR_LINQ;
using Microsoft.EntityFrameworkCore;

Console.OutputEncoding = Encoding.UTF8;

using var db = new ClinicContext("clinic_db", "1234");

Query1(db, "терапевт");
Query2(db);


//1.Лікарі певної спеціальності, відсортовані за кількістю пацієнтів та іменем.
static void Query1(ClinicContext db, string specialty)
{
    Console.WriteLine($"1. Лікарі ({specialty})");
    var res = db.Doctors
        .Where(d => d.Specialty == specialty)
        .Select(d => new
        {
            d.Name,
            PatientCount = d.Appointments.Select(a => a.PatientId).Distinct().Count()
        })
        .OrderByDescending(x => x.PatientCount)
        .ThenBy(x => x.Name)
        .ToList();

    foreach (var x in res)
        Console.WriteLine($"{x.Name} — пацієнтів: {x.PatientCount}");
}
//2. Пацієнти, народжені після 1996, з кількістю їхніх візитів. У форматі словника.
static void Query2(ClinicContext db)
{
    Console.WriteLine("\n2. Пацієнти після 1996");
    var dict = db.Patients
        .Where(p => p.BirthYear > 1996)
        .ToDictionary(p => p.Name, p => p.Appointments.Count);

    foreach (var kv in dict)
        Console.WriteLine($"{kv.Key}: {kv.Value} візитів");
}