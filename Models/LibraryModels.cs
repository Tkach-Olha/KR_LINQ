using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KR_LINQ.Models;

[Table("authors")]
public class Author
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    public string Name { get; set; } = null!;

    [Column("country")]
    public string Country { get; set; } = null!;

    public List<Book> Books { get; set; } = new();
}

[Table("books")]
public class Book
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("title")]
    public string Title { get; set; } = null!;

    [Column("author_id")]
    public int AuthorId { get; set; }

    [Column("year")]
    public short Year { get; set; }

    [Column("price")]
    public decimal Price { get; set; }

    [Column("genre")]
    public string Genre { get; set; } = null!;

    [ForeignKey("AuthorId")]
    public Author Author { get; set; } = null!;

    public List<Loan> Loans { get; set; } = new();
}

[Table("loans")]
public class Loan
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("book_id")]
    public int BookId { get; set; }

    [Column("reader")]
    public string Reader { get; set; } = null!;

    [Column("loan_date")]
    public DateOnly LoanDate { get; set; }

    [Column("return_date")]
    public DateOnly? ReturnDate { get; set; }

    [ForeignKey("BookId")]
    public Book Book { get; set; } = null!;
}