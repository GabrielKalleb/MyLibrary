using System.Net.Http.Json;
using System.Text.Json;
using MyLibrary2.Models;

namespace MyLibrary2.Services;

/// <summary>
/// Tipos de filtro disponíveis na busca.
/// </summary>
public enum SearchFilter
{
    All,        // Busca genérica (q=)
    Title,      // Busca por título (title=)
    Author,     // Busca por autor (author=)
    Publisher,  // Busca por editora (publisher=)
    Isbn10,     // Busca por ISBN-10 (isbn=)
    Isbn13      // Busca por ISBN-13 (isbn=)
}

public class OpenLibraryApiService
{
    private readonly HttpClient _httpClient;
    private const string BaseUrl = "https://openlibrary.org";
    private const string CoverBaseUrl = "https://covers.openlibrary.org";

    // Campos de busca: inclui dados da obra + sub-objeto editions com dados da edição portuguesa
    private const string SearchFields = "key,title,author_name,first_publish_year,number_of_pages_median,cover_i,isbn,publisher," +
        "editions,editions.key,editions.title,editions.cover_i,editions.publisher,editions.isbn_13,editions.isbn_10,editions.number_of_pages,editions.language";

    public OpenLibraryApiService()
    {
        _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(15)
        };
        _httpClient.DefaultRequestHeaders.Add("User-Agent", "MyLibrary2/1.0 (MAUI App)");
    }

    // =============================================
    //  BUSCA PRINCIPAL (search.json + editions)
    // =============================================

    /// <summary>
    /// Busca obras na OpenLibrary com filtro, priorizando edições em português.
    /// Retorna dados do sub-objeto "editions" (título/capa/editora da edição PT).
    /// </summary>
    public async Task<List<OpenLibraryBookDto>> SearchAsync(string query, SearchFilter filter, int limit = 20, int page = 1)
    {
        if (string.IsNullOrWhiteSpace(query))
            return new List<OpenLibraryBookDto>();

        try
        {
            var encodedQuery = Uri.EscapeDataString(query.Trim());
            var queryParam = filter switch
            {
                SearchFilter.Title     => $"title={encodedQuery}",
                SearchFilter.Author    => $"author={encodedQuery}",
                SearchFilter.Publisher => $"publisher={encodedQuery}",
                SearchFilter.Isbn10    => $"isbn={encodedQuery}",
                SearchFilter.Isbn13    => $"isbn={encodedQuery}",
                _                      => $"q={encodedQuery}"  // SearchFilter.All
            };

            // language=por filtra para obras com edições em português
            // editions são filtradas automaticamente para o idioma selecionado
            var url = $"{BaseUrl}/search.json?{queryParam}&language=por&limit={limit}&page={page}&fields={SearchFields}";

            System.Diagnostics.Debug.WriteLine($"[OpenLibraryApi] URL: {url}");

            var response = await _httpClient.GetFromJsonAsync<OpenLibraryResponse>(url);
            return response?.Docs ?? new List<OpenLibraryBookDto>();
        }
        catch (TaskCanceledException)
        {
            System.Diagnostics.Debug.WriteLine("[OpenLibraryApi] Timeout na requisição.");
            return new List<OpenLibraryBookDto>();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[OpenLibraryApi] Erro na busca: {ex.Message}");
            return new List<OpenLibraryBookDto>();
        }
    }

    // =============================================
    //  BUSCA DIRETA POR ISBN (/isbn/{isbn}.json)
    // =============================================

    /// <summary>
    /// Busca uma edição específica diretamente pelo ISBN.
    /// Retorna os dados exatos da edição (título, editora, capa, sinopse, etc).
    /// Muito mais rápido e preciso que a search API para ISBN.
    /// </summary>
    public async Task<OpenLibraryEditionDto?> GetEditionByIsbnAsync(string isbn)
    {
        if (string.IsNullOrWhiteSpace(isbn))
            return null;

        try
        {
            var cleanIsbn = isbn.Trim().Replace("-", "");
            var url = $"{BaseUrl}/isbn/{cleanIsbn}.json";

            System.Diagnostics.Debug.WriteLine($"[OpenLibraryApi] ISBN URL: {url}");

            return await _httpClient.GetFromJsonAsync<OpenLibraryEditionDto>(url);
        }
        catch (TaskCanceledException)
        {
            System.Diagnostics.Debug.WriteLine("[OpenLibraryApi] Timeout na requisição ISBN.");
            return null;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[OpenLibraryApi] Erro na busca por ISBN: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Busca o nome de um autor pela sua key (ex: "/authors/OL34221A").
    /// </summary>
    public async Task<string?> GetAuthorNameAsync(string authorKey)
    {
        try
        {
            var url = $"{BaseUrl}{authorKey}.json";
            var json = await _httpClient.GetFromJsonAsync<JsonElement>(url);

            if (json.TryGetProperty("name", out var name))
                return name.GetString();

            return null;
        }
        catch
        {
            return null;
        }
    }

    // =============================================
    //  COVER URLs
    // =============================================

    /// <summary>
    /// Gera a URL da capa do livro a partir do cover_i (ID da capa).
    /// Tamanhos: S (pequeno ~40px), M (médio ~180px), L (grande ~480px).
    /// </summary>
    public static string? GetCoverUrl(int? coverId, string size = "M")
    {
        if (coverId is null || coverId <= 0)
            return null;

        return $"{CoverBaseUrl}/b/id/{coverId}-{size}.jpg";
    }

    /// <summary>
    /// Gera a URL da capa do livro a partir do ISBN.
    /// Alternativa útil quando o cover_i não está disponível.
    /// </summary>
    public static string? GetCoverUrlByIsbn(string? isbn, string size = "M")
    {
        if (string.IsNullOrWhiteSpace(isbn))
            return null;

        return $"{CoverBaseUrl}/b/isbn/{isbn}-{size}.jpg";
    }

    /// <summary>
    /// Tenta obter a melhor URL de capa disponível: primeiro por cover_i, depois por ISBN.
    /// </summary>
    public static string? GetBestCoverUrl(int? coverId, List<string>? isbns, string size = "M")
    {
        var url = GetCoverUrl(coverId, size);
        if (url is not null)
            return url;

        var isbn = isbns?.FirstOrDefault();
        return GetCoverUrlByIsbn(isbn, size);
    }
}
