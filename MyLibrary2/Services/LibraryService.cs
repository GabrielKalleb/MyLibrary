using MyLibrary2.Models;
using MyLibrary2.Repositories;

namespace MyLibrary2.Services;

/// <summary>
/// Serviço central que orquestra a lógica de negócio entre a API (OpenLibrary) e o banco local (SQLite).
/// Converte DTOs da API em entidades do banco e coordena operações complexas.
/// </summary>
public class LibraryService
{
    private readonly LocalDatabaseRepository _repository;
    private readonly OpenLibraryApiService _apiService;

    public LibraryService(LocalDatabaseRepository repository, OpenLibraryApiService apiService)
    {
        _repository = repository;
        _apiService = apiService;
    }

    // =============================================
    //  BUSCA (API → DTO)
    // =============================================

    /// <summary>
    /// Pesquisa livros na OpenLibrary com filtro e idioma português.
    /// Para ISBN, usa o endpoint direto /isbn/ que retorna a edição exata.
    /// </summary>
    public async Task<List<OpenLibraryBookDto>> SearchBooksOnlineAsync(string query, SearchFilter filter = SearchFilter.All, int limit = 20, int page = 1)
    {
        // Para ISBN, usar endpoint direto (mais rápido e preciso)
        if (filter == SearchFilter.Isbn10 || filter == SearchFilter.Isbn13)
        {
            var edition = await _apiService.GetEditionByIsbnAsync(query);
            if (edition is not null)
            {
                var dto = await ConvertEditionToDtoAsync(edition, query);
                return new List<OpenLibraryBookDto> { dto };
            }
            return new List<OpenLibraryBookDto>();
        }

        return await _apiService.SearchAsync(query, filter, limit, page);
    }

    // =============================================
    //  ADICIONAR LIVRO À BIBLIOTECA (DTO → Book → SQLite)
    // =============================================

    /// <summary>
    /// Converte um DTO da OpenLibrary em uma entidade Book local e a salva no SQLite.
    /// Este é o ponto central de "adicionar à biblioteca".
    /// </summary>
    public async Task<Book> AddBookToLibraryAsync(OpenLibraryBookDto dto)
    {
        var book = ConvertDtoToBook(dto);
        await _repository.SaveBookAsync(book);
        return book;
    }

    /// <summary>
    /// Converte um DTO da OpenLibrary e já adiciona o livro a categorias específicas.
    /// </summary>
    public async Task<Book> AddBookToLibraryWithCategoriesAsync(OpenLibraryBookDto dto, List<int> categoryIds)
    {
        var book = await AddBookToLibraryAsync(dto);

        foreach (var categoryId in categoryIds)
        {
            await _repository.AddBookToCategoryAsync(book.Id, categoryId);
        }

        return book;
    }

    // =============================================
    //  GERENCIAMENTO DE LIVROS LOCAIS
    // =============================================

    /// <summary>
    /// Atualiza o status de leitura de um livro (QUERO_LER, LENDO, LIDO, PAUSADO).
    /// </summary>
    public async Task UpdateBookStatusAsync(string bookId, string newStatus)
    {
        var book = await _repository.GetBookByIdAsync(bookId);
        if (book is not null)
        {
            book.Status = newStatus;
            await _repository.SaveBookAsync(book);
        }
    }

    /// <summary>
    /// Atualiza a nota pessoal do usuário para um livro (1 a 10).
    /// </summary>
    public async Task UpdateBookRatingAsync(string bookId, int rating)
    {
        var book = await _repository.GetBookByIdAsync(bookId);
        if (book is not null)
        {
            book.Rating = Math.Clamp(rating, 1, 10);
            await _repository.SaveBookAsync(book);
        }
    }

    /// <summary>
    /// Remove um livro completamente da biblioteca local.
    /// </summary>
    public async Task RemoveBookFromLibraryAsync(string bookId)
    {
        var book = await _repository.GetBookByIdAsync(bookId);
        if (book is not null)
        {
            await _repository.DeleteBookAsync(book);
        }
    }

    /// <summary>
    /// Verifica se um livro já está salvo na biblioteca local.
    /// Útil para mostrar "Já na biblioteca" na tela de navegação.
    /// </summary>
    public async Task<bool> IsBookInLibraryAsync(string bookId)
    {
        var book = await _repository.GetBookByIdAsync(bookId);
        return book is not null;
    }

    // =============================================
    //  CATEGORIAS
    // =============================================

    public async Task<List<Category>> GetAllCategoriesAsync() =>
        await _repository.GetAllCategoriesAsync();

    public async Task CreateCategoryAsync(string name) =>
        await _repository.CreateCategoryAsync(new Category { Name = name });

    public async Task RenameCategoryAsync(int categoryId, string newName)
    {
        var categories = await _repository.GetAllCategoriesAsync();
        var category = categories.FirstOrDefault(c => c.Id == categoryId);
        if (category is not null)
        {
            category.Name = newName;
            await _repository.UpdateCategoryAsync(category);
        }
    }

    public async Task DeleteCategoryAsync(int categoryId)
    {
        var categories = await _repository.GetAllCategoriesAsync();
        var category = categories.FirstOrDefault(c => c.Id == categoryId);
        if (category is not null)
        {
            await _repository.DeleteCategoryAsync(category);
        }
    }

    // =============================================
    //  CONSULTAS (BIBLIOTECA LOCAL)
    // =============================================

    public async Task<List<Book>> GetAllBooksAsync() =>
        await _repository.GetAllBooksAsync();

    public async Task<List<Book>> GetBooksByCategoryAsync(int categoryId) =>
        await _repository.GetBooksByCategoryAsync(categoryId);

    public async Task<List<Book>> GetUncategorizedBooksAsync() =>
        await _repository.GetUncategorizedBooksAsync();

    public async Task<List<Book>> SearchLocalBooksAsync(string query) =>
        await _repository.SearchLocalBooksAsync(query);

    public async Task<List<Category>> GetCategoriesForBookAsync(string bookId) =>
        await _repository.GetCategoriesForBookAsync(bookId);

    public async Task SetCategoriesForBookAsync(string bookId, List<int> categoryIds) =>
        await _repository.SetCategoriesForBookAsync(bookId, categoryIds);

    public async Task<int> GetBookCountAsync() =>
        await _repository.GetBookCountAsync();

    // =============================================
    //  HELPERS (CONVERSÃO)
    // =============================================

    /// <summary>
    /// Converte um DTO vindo da API OpenLibrary para uma entidade Book do banco local.
    /// Usa as propriedades Display* que priorizam dados da edição portuguesa.
    /// </summary>
    private static Book ConvertDtoToBook(OpenLibraryBookDto dto)
    {
        return new Book
        {
            Id = dto.DisplayKey,
            Title = dto.DisplayTitle ?? "Sem título",
            Author = dto.AuthorNames is not null ? string.Join(", ", dto.AuthorNames) : null,
            Publisher = dto.DisplayPublisher,
            PublishedYear = dto.FirstPublishYear,
            PageCount = dto.DisplayPages,
            Isbn = dto.DisplayIsbn,
            CoverUrl = OpenLibraryApiService.GetBestCoverUrl(dto.DisplayCoverId, dto.Isbns, "L"),
            Status = "QUERO_LER",
            Rating = null,
            AddedAt = DateTime.Now
        };
    }

    /// <summary>
    /// Converte um EditionDto (retornado pelo endpoint /isbn/) em um OpenLibraryBookDto
    /// para manter compatibilidade com o restante da aplicação.
    /// </summary>
    private async Task<OpenLibraryBookDto> ConvertEditionToDtoAsync(OpenLibraryEditionDto edition, string searchedIsbn)
    {
        // Buscar nome do autor
        string? authorName = null;
        if (edition.Authors?.Count > 0)
        {
            authorName = await _apiService.GetAuthorNameAsync(edition.Authors[0].Key);
        }

        return new OpenLibraryBookDto
        {
            Key = edition.Works?.FirstOrDefault()?.Key ?? edition.Key,
            Title = edition.Title,
            AuthorNames = authorName is not null ? new List<string> { authorName } : null,
            CoverId = edition.Covers?.FirstOrDefault(),
            Publishers = edition.Publishers,
            Isbns = edition.Isbn13 ?? edition.Isbn10 ?? new List<string> { searchedIsbn },
            NumberOfPagesMedian = edition.NumberOfPages,
        };
    }
}
