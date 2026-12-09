using System.Text;
using KR_LINQ;
using Microsoft.EntityFrameworkCore;

Console.OutputEncoding = Encoding.UTF8;

using var db = new ClinicContext("clinic_db", "1234");

Query1(db, "терапевт");
Query2(db);
Query3(db);
Query4(db);
Query5(db);
Query6(db);
Query7(db);
Query8(db, 400m);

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
//3.Для кожного лікаря сума, середня, мінімальна та максимальна вартість прийомів.
static void Query3(ClinicContext db)
{
    Console.WriteLine("\n3. Статистика вартості по лікарях");
    var res = db.Doctors
        .Select(d => new
        {
            d.Name,
            Sum = d.Appointments.Where(a => a.Cost != null).Sum(a => (decimal?)a.Cost) ?? 0m,
            Avg = d.Appointments.Where(a => a.Cost != null).Average(a => (decimal?)a.Cost) ?? 0m,
            Min = d.Appointments.Where(a => a.Cost != null).Min(a => (decimal?)a.Cost) ?? 0m,
            Max = d.Appointments.Where(a => a.Cost != null).Max(a => (decimal?)a.Cost) ?? 0m
        })
        .ToList();

    foreach (var x in res)
        Console.WriteLine($"{x.Name}: Сума={x.Sum}, Сер={x.Avg:F2}, Мін={x.Min}, Макс={x.Max}");
}
//4.Один алфавітний список імен усіх лікарів і пацієнтів, сортований за прізвищем, іменем, по-батькові.
static void Query4(ClinicContext db)
{
    Console.WriteLine("\n4. Усі лікарі та пацієнти за алфавітом");
    var allNames = db.Doctors.Select(d => d.Name)
        .Concat(db.Patients.Select(p => p.Name))
        .ToList()
        .OrderBy(n => n.Split(' ').ElementAtOrDefault(0) ?? "")
        .ThenBy(n => n.Split(' ').ElementAtOrDefault(1) ?? "")
        .ThenBy(n => n.Split(' ').ElementAtOrDefault(2) ?? "");

    foreach (var name in allNames)
        Console.WriteLine(name);
}
//5.Для кожного пацієнта вивести дати його першого і останнього візитів.
static void Query5(ClinicContext db)
{
    Console.WriteLine("\n5. Перший та останній візити пацієнтів");
    var res = db.Patients
        .Select(p => new
        {
            p.Name,
            First = p.Appointments.Min(a => (DateTime?)a.AppointmentDate),
            Last = p.Appointments.Max(a => (DateTime?)a.AppointmentDate)
        })
        .ToList();

    foreach (var x in res)
        Console.WriteLine($"{x.Name}: перший = {x.First?.ToString("dd.MM.yyyy") ?? "-"}, останній = {x.Last?.ToString("dd.MM.yyyy") ?? "-"}");
}
//6.Для кожного місяця виведіть кількість прийомів і сумарну вартість (від найприбутковішого).
static void Query6(ClinicContext db)
{
    Console.WriteLine("\n6. Місяці за прибутковістю");
    var res = db.Appointments
        .GroupBy(a => new { a.AppointmentDate.Year, a.AppointmentDate.Month })
        .Select(g => new
        {
            g.Key.Year,
            g.Key.Month,
            Count = g.Count(),
            Total = g.Sum(a => a.Cost ?? 0m)
        })
        .OrderByDescending(x => x.Total)
        .ToList();

    foreach (var x in res)
        Console.WriteLine($"{x.Month:D2}.{x.Year}: прийомів = {x.Count}, сума = {x.Total:F2}");
}
//7.Пацієнти, які були і у терапевта, і у хірурга, але не були в офтальмолога.
static void Query7(ClinicContext db)
{
    Console.WriteLine("\n7. Пацієнти (терапевт + хірург, без офтальмолога)");
    var res = db.Patients
        .Where(p => p.Appointments.Any(a => a.Doctor.Specialty == "терапевт")
                 && p.Appointments.Any(a => a.Doctor.Specialty == "хірург")
                 && !p.Appointments.Any(a => a.Doctor.Specialty == "офтальмолог"))
        .ToList();

    foreach (var p in res)
        Console.WriteLine($"{p.Id}. {p.Name}");
}
//8.Перелік візитів, дорожчих за P, та їх сума, зведені в один текстовий рядок через «;».
static void Query8(ClinicContext db, decimal p)
{
    Console.WriteLine($"\n8. Візити дорожчі за {p}");
    var list = db.Appointments
        .Include(a => a.Doctor)
        .Include(a => a.Patient)
        .Where(a => a.Cost > p)
        .ToList();

    var items = list.Select(a => $"{a.AppointmentDate:dd.MM.yyyy} {a.Patient.Name} ({a.Doctor.Name}) - {a.Cost} грн");
    decimal sum = list.Sum(a => a.Cost ?? 0m);
    string result = string.Join("; ", items) + $"; Загальна сума: {sum} грн";

    Console.WriteLine(result);
}