using System.Text.Json.Serialization;

namespace MyLibrary2.Models;

// =============================================
//  RESPOSTA DE BUSCA (search.json)
// =============================================

public class OpenLibraryResponse
{
    [JsonPropertyName("numFound")]
    public int NumFound { get; set; }

    [JsonPropertyName("start")]
    public int Start { get; set; }

    [JsonPropertyName("docs")]
    public List<OpenLibraryBookDto> Docs { get; set; } = new();
}

/// <summary>
/// DTO de nível "Work" (obra) retornado pela Search API.
/// O título aqui pode estar no idioma original (ex: "Les Robots" em francês).
/// Para obter o título da edição portuguesa, use o sub-objeto Editions.
/// </summary>
public class OpenLibraryBookDto
{
    [JsonPropertyName("key")]
    public string Key { get; set; } // Ex: "/works/OL45883W"

    [JsonPropertyName("title")]
    public string Title { get; set; }

    [JsonPropertyName("author_name")]
    public List<string>? AuthorNames { get; set; }

    [JsonPropertyName("first_publish_year")]
    public int? FirstPublishYear { get; set; }

    [JsonPropertyName("number_of_pages_median")]
    public int? NumberOfPagesMedian { get; set; }

    [JsonPropertyName("cover_i")]
    public int? CoverId { get; set; }

    [JsonPropertyName("isbn")]
    public List<string>? Isbns { get; set; }

    [JsonPropertyName("publisher")]
    public List<string>? Publishers { get; set; }

    [JsonPropertyName("editions")]
    public EditionsResult? Editions { get; set; }

    // =============================================
    //  Propriedades derivadas — priorizam dados da edição PT
    // =============================================

    /// <summary>
    /// Título da edição portuguesa (se disponível), senão o título da obra.
    /// </summary>
    [JsonIgnore]
    public string DisplayTitle => PortugueseEdition?.Title ?? Title;

    /// <summary>
    /// Cover ID da edição portuguesa (se disponível), senão o da obra.
    /// </summary>
    [JsonIgnore]
    public int? DisplayCoverId => PortugueseEdition?.CoverId ?? CoverId;

    /// <summary>
    /// Editora da edição portuguesa (se disponível), senão a primeira da obra.
    /// </summary>
    [JsonIgnore]
    public string? DisplayPublisher => PortugueseEdition?.Publishers?.FirstOrDefault() ?? Publishers?.FirstOrDefault();

    /// <summary>
    /// ISBN da edição portuguesa.
    /// </summary>
    [JsonIgnore]
    public string? DisplayIsbn => PortugueseEdition?.Isbn13?.FirstOrDefault()
                                ?? PortugueseEdition?.Isbn10?.FirstOrDefault()
                                ?? Isbns?.FirstOrDefault();

    /// <summary>
    /// Key da edição portuguesa (se disponível), senão a key da obra.
    /// </summary>
    [JsonIgnore]
    public string DisplayKey => PortugueseEdition?.Key ?? Key;

    /// <summary>
    /// Número de páginas da edição portuguesa (se disponível).
    /// </summary>
    [JsonIgnore]
    public int? DisplayPages => PortugueseEdition?.NumberOfPages ?? NumberOfPagesMedian;

    /// <summary>
    /// Primeira edição portuguesa encontrada no sub-objeto editions.
    /// </summary>
    [JsonIgnore]
    public EditionDoc? PortugueseEdition => Editions?.Docs?.FirstOrDefault();
}

// =============================================
//  SUB-OBJETO EDITIONS (edições filtradas por idioma)
// =============================================

public class EditionsResult
{
    [JsonPropertyName("numFound")]
    public int NumFound { get; set; }

    [JsonPropertyName("docs")]
    public List<EditionDoc>? Docs { get; set; }
}

public class EditionDoc
{
    [JsonPropertyName("key")]
    public string? Key { get; set; } // Ex: "/books/OL26804432M"

    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("cover_i")]
    public int? CoverId { get; set; }

    [JsonPropertyName("publisher")]
    public List<string>? Publishers { get; set; }

    [JsonPropertyName("isbn_13")]
    public List<string>? Isbn13 { get; set; }

    [JsonPropertyName("isbn_10")]
    public List<string>? Isbn10 { get; set; }

    [JsonPropertyName("number_of_pages")]
    public int? NumberOfPages { get; set; }

    [JsonPropertyName("language")]
    public List<string>? Languages { get; set; }
}

// =============================================
//  RESPOSTA DO ENDPOINT /isbn/{isbn}.json
// =============================================

/// <summary>
/// DTO para o endpoint direto de ISBN (/isbn/{isbn}.json).
/// Retorna dados específicos de uma edição.
/// </summary>
public class OpenLibraryEditionDto
{
    [JsonPropertyName("key")]
    public string Key { get; set; } // Ex: "/books/OL26804432M"

    [JsonPropertyName("title")]
    public string Title { get; set; }

    [JsonPropertyName("publishers")]
    public List<string>? Publishers { get; set; }

    [JsonPropertyName("publish_date")]
    public string? PublishDate { get; set; }

    [JsonPropertyName("number_of_pages")]
    public int? NumberOfPages { get; set; }

    [JsonPropertyName("covers")]
    public List<int>? Covers { get; set; }

    [JsonPropertyName("isbn_10")]
    public List<string>? Isbn10 { get; set; }

    [JsonPropertyName("isbn_13")]
    public List<string>? Isbn13 { get; set; }

    [JsonPropertyName("authors")]
    public List<AuthorRef>? Authors { get; set; }

    [JsonPropertyName("works")]
    public List<WorkRef>? Works { get; set; }

    [JsonPropertyName("description")]
    public object? Description { get; set; } // Pode ser string ou { type, value }

    [JsonPropertyName("physical_format")]
    public string? PhysicalFormat { get; set; }
}

public class AuthorRef
{
    [JsonPropertyName("key")]
    public string Key { get; set; } // Ex: "/authors/OL34221A"
}

public class WorkRef
{
    [JsonPropertyName("key")]
    public string Key { get; set; } // Ex: "/works/OL46241W"
}
