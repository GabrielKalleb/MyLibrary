using SQLite;

namespace MyLibrary2.Models;

[Table("Book")]
public class Book
{
    // O identificador da OpenLibrary, ex: "/works/OL45883W"
    [PrimaryKey]
    public string Id { get; set; }

    public string? Isbn { get; set; }

    [NotNull]
    public string Title { get; set; }

    public string? Author { get; set; } // Autores concatenados em string

    public string? Publisher { get; set; }

    [Column("published_year")]
    public int? PublishedYear { get; set; }

    [Column("page_count")]
    public int? PageCount { get; set; }

    public string? Synopsis { get; set; }

    [Column("cover_url")]
    public string? CoverUrl { get; set; }

    // Status possíveis: QUERO_LER, LENDO, LIDO, PAUSADO
    public string Status { get; set; } = "QUERO_LER";

    // Nota de 1 a 10
    public int? Rating { get; set; }

    [Column("added_at")]
    public DateTime AddedAt { get; set; } = DateTime.Now;
}
