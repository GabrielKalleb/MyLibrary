using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MyLibrary2.Models;
using MyLibrary2.Services;

namespace MyLibrary2.ViewModels;

public partial class BrowseViewModel : ObservableObject
{
    private readonly LibraryService _libraryService;

    public BrowseViewModel(LibraryService libraryService)
    {
        _libraryService = libraryService;
    }

    [ObservableProperty]
    public partial string SearchQuery { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool IsBusy { get; set; }

    [ObservableProperty]
    public partial bool HasResults { get; set; }

    [ObservableProperty]
    public partial bool ShowEmptyMessage { get; set; }

    [ObservableProperty]
    public partial int SelectedFilterIndex { get; set; }

    /// <summary>
    /// Opções do menu suspenso de filtro.
    /// </summary>
    public List<string> FilterOptions { get; } = new()
    {
        "Tudo",
        "Título",
        "Autor",
        "Editora",
        "ISBN 10",
        "ISBN 13"
    };

    /// <summary>
    /// Texto exibido no botão de filtro.
    /// </summary>
    public string SelectedFilterLabel => FilterOptions[SelectedFilterIndex];

    partial void OnSelectedFilterIndexChanged(int value)
    {
        OnPropertyChanged(nameof(SelectedFilterLabel));
    }

    public ObservableCollection<OpenLibraryBookDto> SearchResults { get; } = new();

    /// <summary>
    /// Converte o índice no enum SearchFilter.
    /// </summary>
    private SearchFilter GetCurrentFilter() => SelectedFilterIndex switch
    {
        1 => SearchFilter.Title,
        2 => SearchFilter.Author,
        3 => SearchFilter.Publisher,
        4 => SearchFilter.Isbn10,
        5 => SearchFilter.Isbn13,
        _ => SearchFilter.All
    };

    /// <summary>
    /// Abre um menu nativo (ActionSheet) para selecionar o filtro.
    /// </summary>
    [RelayCommand]
    private async Task OpenFilterMenuAsync()
    {
        var result = await Shell.Current.DisplayActionSheet(
            "Filtrar por", "Cancelar", null,
            FilterOptions.ToArray());

        if (result is not null && result != "Cancelar")
        {
            var index = FilterOptions.IndexOf(result);
            if (index >= 0)
                SelectedFilterIndex = index;
        }
    }

    [RelayCommand]
    private async Task SearchAsync()
    {
        var query = SearchQuery?.Trim();
        if (string.IsNullOrWhiteSpace(query))
            return;

        try
        {
            IsBusy = true;
            ShowEmptyMessage = false;
            SearchResults.Clear();

            var filter = GetCurrentFilter();
            var results = await _libraryService.SearchBooksOnlineAsync(query, filter, limit: 20);

            foreach (var book in results)
            {
                SearchResults.Add(book);
            }

            HasResults = SearchResults.Count > 0;
            ShowEmptyMessage = !HasResults;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[BrowseVM] Erro na busca: {ex.Message}");
            ShowEmptyMessage = true;
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// Clique simples → abre a página de detalhes do livro.
    /// </summary>
    [RelayCommand]
    private async Task OpenBookDetailsAsync(OpenLibraryBookDto book)
    {
        if (book is null) return;

        var navigationParameter = new Dictionary<string, object>
        {
            { "BookDto", book }
        };

        await Shell.Current.GoToAsync("BookDetailsPage", navigationParameter);
    }

    /// <summary>
    /// Long-press → adiciona o livro rapidamente à biblioteca.
    /// </summary>
    [RelayCommand]
    private async Task AddToLibraryAsync(OpenLibraryBookDto book)
    {
        if (book is null) return;

        try
        {
            var alreadyExists = await _libraryService.IsBookInLibraryAsync(book.Key);
            if (alreadyExists)
            {
                await Shell.Current.DisplayAlert("Aviso", $"\"{book.Title}\" já está na sua biblioteca.", "OK");
                return;
            }

            await _libraryService.AddBookToLibraryAsync(book);
            await Shell.Current.DisplayAlert("Sucesso", $"\"{book.Title}\" foi adicionado à sua biblioteca!", "OK");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[BrowseVM] Erro ao adicionar: {ex.Message}");
            await Shell.Current.DisplayAlert("Erro", "Não foi possível adicionar o livro.", "OK");
        }
    }

    [RelayCommand]
    private void ScanBarcode()
    {
        // TODO: Implementar scanner de código de barras futuramente
        Shell.Current.DisplayAlert("Em breve", "O scanner de código de barras será implementado em breve.", "OK");
    }
}
