using SQLite;

namespace MyLibrary2.Models;

[Table("Book_Category")]
public class BookCategory
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    [Column("book_id")]
    [NotNull]
    public string BookId { get; set; }

    [Indexed]
    [Column("category_id")]
    [NotNull]
    public int CategoryId { get; set; }
}
