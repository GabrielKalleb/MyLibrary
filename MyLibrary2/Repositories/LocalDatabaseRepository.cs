using SQLite;
using MyLibrary2.Models;

namespace MyLibrary2.Repositories;

public class LocalDatabaseRepository
{
    private SQLiteAsyncConnection _database;
    private readonly string _dbPath;

    public LocalDatabaseRepository()
    {
        _dbPath = Path.Combine(FileSystem.AppDataDirectory, "mylibrary.db3");
    }

    /// <summary>
    /// Inicializa a conexão e cria as tabelas caso não existam.
    /// </summary>
    private async Task InitAsync()
    {
        if (_database is not null)
            return;

        _database = new SQLiteAsyncConnection(_dbPath, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);

        await _database.CreateTableAsync<Book>();
        await _database.CreateTableAsync<Category>();
        await _database.CreateTableAsync<BookCategory>();
    }

    // =============================================
    //  LIVROS (CRUD)
    // =============================================

    /// <summary>
    /// Retorna todos os livros salvos na biblioteca local.
    /// </summary>
    public async Task<List<Book>> GetAllBooksAsync()
    {
        await InitAsync();
        return await _database.Table<Book>().ToListAsync();
    }

    /// <summary>
    /// Busca um livro pelo seu ID (key da OpenLibrary).
    /// </summary>
    public async Task<Book?> GetBookByIdAsync(string id)
    {
        await InitAsync();
        return await _database.Table<Book>().FirstOrDefaultAsync(b => b.Id == id);
    }

    /// <summary>
    /// Adiciona ou atualiza um livro no banco de dados local.
    /// Se o livro já existir (mesmo Id), ele será atualizado.
    /// </summary>
    public async Task<int> SaveBookAsync(Book book)
    {
        await InitAsync();
        var existing = await GetBookByIdAsync(book.Id);
        if (existing is not null)
            return await _database.UpdateAsync(book);
        else
            return await _database.InsertAsync(book);
    }

    /// <summary>
    /// Remove um livro e todas as suas associações de categoria.
    /// </summary>
    public async Task<int> DeleteBookAsync(Book book)
    {
        await InitAsync();
        // Remove associações na tabela de junção primeiro
        await _database.ExecuteAsync("DELETE FROM Book_Category WHERE book_id = ?", book.Id);
        return await _database.DeleteAsync(book);
    }

    /// <summary>
    /// Pesquisa livros locais por título (busca parcial).
    /// </summary>
    public async Task<List<Book>> SearchLocalBooksAsync(string query)
    {
        await InitAsync();
        var lowerQuery = query.ToLower();
        return await _database.Table<Book>()
            .Where(b => b.Title.ToLower().Contains(lowerQuery) ||
                        (b.Author != null && b.Author.ToLower().Contains(lowerQuery)))
            .ToListAsync();
    }

    // =============================================
    //  CATEGORIAS (CRUD)
    // =============================================

    /// <summary>
    /// Retorna todas as categorias criadas pelo usuário.
    /// </summary>
    public async Task<List<Category>> GetAllCategoriesAsync()
    {
        await InitAsync();
        return await _database.Table<Category>().ToListAsync();
    }

    /// <summary>
    /// Cria uma nova categoria. Retorna o ID gerado.
    /// </summary>
    public async Task<int> CreateCategoryAsync(Category category)
    {
        await InitAsync();
        return await _database.InsertAsync(category);
    }

    /// <summary>
    /// Atualiza o nome de uma categoria existente.
    /// </summary>
    public async Task<int> UpdateCategoryAsync(Category category)
    {
        await InitAsync();
        return await _database.UpdateAsync(category);
    }

    /// <summary>
    /// Deleta uma categoria e remove todas as associações de livros a ela.
    /// </summary>
    public async Task<int> DeleteCategoryAsync(Category category)
    {
        await InitAsync();
        await _database.ExecuteAsync("DELETE FROM Book_Category WHERE category_id = ?", category.Id);
        return await _database.DeleteAsync(category);
    }

    // =============================================
    //  ASSOCIAÇÃO LIVRO ↔ CATEGORIA
    // =============================================

    /// <summary>
    /// Associa um livro a uma categoria.
    /// </summary>
    public async Task AddBookToCategoryAsync(string bookId, int categoryId)
    {
        await InitAsync();
        // Evita duplicatas
        var existing = await _database.Table<BookCategory>()
            .FirstOrDefaultAsync(bc => bc.BookId == bookId && bc.CategoryId == categoryId);

        if (existing is null)
        {
            await _database.InsertAsync(new BookCategory
            {
                BookId = bookId,
                CategoryId = categoryId
            });
        }
    }

    /// <summary>
    /// Remove a associação de um livro com uma categoria.
    /// </summary>
    public async Task RemoveBookFromCategoryAsync(string bookId, int categoryId)
    {
        await InitAsync();
        await _database.ExecuteAsync(
            "DELETE FROM Book_Category WHERE book_id = ? AND category_id = ?",
            bookId, categoryId);
    }

    /// <summary>
    /// Retorna os livros de uma categoria específica.
    /// </summary>
    public async Task<List<Book>> GetBooksByCategoryAsync(int categoryId)
    {
        await InitAsync();
        // JOIN entre Book e Book_Category
        return await _database.QueryAsync<Book>(
            @"SELECT b.* FROM Book b 
              INNER JOIN Book_Category bc ON b.Id = bc.book_id 
              WHERE bc.category_id = ?", categoryId);
    }

    /// <summary>
    /// Retorna os livros que NÃO pertencem a nenhuma categoria ("Sem categoria").
    /// </summary>
    public async Task<List<Book>> GetUncategorizedBooksAsync()
    {
        await InitAsync();
        return await _database.QueryAsync<Book>(
            @"SELECT b.* FROM Book b 
              WHERE b.Id NOT IN (SELECT book_id FROM Book_Category)");
    }

    /// <summary>
    /// Retorna as categorias às quais um livro específico pertence.
    /// </summary>
    public async Task<List<Category>> GetCategoriesForBookAsync(string bookId)
    {
        await InitAsync();
        return await _database.QueryAsync<Category>(
            @"SELECT c.* FROM Category c 
              INNER JOIN Book_Category bc ON c.Id = bc.category_id 
              WHERE bc.book_id = ?", bookId);
    }

    /// <summary>
    /// Define as categorias de um livro (remove as antigas e insere as novas).
    /// Usado quando o usuário marca/desmarca categorias em um checkbox.
    /// </summary>
    public async Task SetCategoriesForBookAsync(string bookId, List<int> categoryIds)
    {
        await InitAsync();
        // Remove todas as associações existentes
        await _database.ExecuteAsync("DELETE FROM Book_Category WHERE book_id = ?", bookId);

        // Insere as novas associações
        foreach (var categoryId in categoryIds)
        {
            await _database.InsertAsync(new BookCategory
            {
                BookId = bookId,
                CategoryId = categoryId
            });
        }
    }

    /// <summary>
    /// Retorna a contagem total de livros na biblioteca.
    /// </summary>
    public async Task<int> GetBookCountAsync()
    {
        await InitAsync();
        return await _database.Table<Book>().CountAsync();
    }

    /// <summary>
    /// Retorna a contagem de livros em uma categoria específica.
    /// </summary>
    public async Task<int> GetBookCountByCategoryAsync(int categoryId)
    {
        await InitAsync();
        return await _database.Table<BookCategory>()
            .Where(bc => bc.CategoryId == categoryId)
            .CountAsync();
    }
}
