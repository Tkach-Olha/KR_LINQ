using Microsoft.EntityFrameworkCore;
using KR_LINQ.Models;
using System.Collections.Generic;
using System.Numerics;

namespace KR_LINQ;

public abstract class BasePostgresContext : DbContext
{
    private readonly string _dbName;
    private readonly string _password;

    protected BasePostgresContext(string dbName, string password)
    {
        _dbName = dbName;
        _password = password;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var connectionString = $"Host=localhost;Port=5432;Database={_dbName};Username=postgres;Password={_password};";
        optionsBuilder.UseNpgsql(connectionString);
    }
}

public class LibraryContext : BasePostgresContext
{
    public LibraryContext(string dbName, string password) : base(dbName, password) { }
    public DbSet<Author> Authors { get; set; }
    public DbSet<Book> Books { get; set; }
    public DbSet<Loan> Loans { get; set; }
}

public class ShopContext : BasePostgresContext
{
    public ShopContext(string dbName, string password) : base(dbName, password) { }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
}

public class UniversityContext : BasePostgresContext
{
    public UniversityContext(string dbName, string password) : base(dbName, password) { }
    public DbSet<Student> Students { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<Enrollment> Enrollments { get; set; }
}

public class ClinicContext : BasePostgresContext
{
    public ClinicContext(string dbName, string password) : base(dbName, password) { }
    public DbSet<Doctor> Doctors { get; set; }
    public DbSet<Patient> Patients { get; set; }
    public DbSet<Appointment> Appointments { get; set; }
}