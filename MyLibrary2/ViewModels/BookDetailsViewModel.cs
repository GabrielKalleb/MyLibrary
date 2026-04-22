using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MyLibrary2.Models;
using MyLibrary2.Services;

namespace MyLibrary2.ViewModels;

[QueryProperty(nameof(BookDto), "BookDto")]
public partial class BookDetailsViewModel : ObservableObject
{
    private readonly LibraryService _libraryService;

    public BookDetailsViewModel(LibraryService libraryService)
    {
        _libraryService = libraryService;
    }

    [ObservableProperty]
    public partial OpenLibraryBookDto? BookDto { get; set; }

    [ObservableProperty]
    public partial bool IsInLibrary { get; set; }

    // Propriedades formatadas para exibição (priorizam dados da edição portuguesa)
    public string DetailTitle => BookDto?.DisplayTitle ?? "Sem título";
    public string DetailAuthor => BookDto?.AuthorNames is not null
        ? string.Join(", ", BookDto.AuthorNames) : "Autor desconhecido";
    public string DetailPublisher => BookDto?.DisplayPublisher ?? "Editora desconhecida";
    public string DetailYear => BookDto?.FirstPublishYear?.ToString() ?? "—";
    public string DetailPages => BookDto?.DisplayPages?.ToString() ?? "—";
    public string DetailIsbn => BookDto?.DisplayIsbn ?? "—";
    public string? DetailCoverUrl => OpenLibraryApiService.GetBestCoverUrl(BookDto?.DisplayCoverId, BookDto?.Isbns, "L");

    partial void OnBookDtoChanged(OpenLibraryBookDto? value)
    {
        // Notifica todas as propriedades derivadas quando o DTO muda
        OnPropertyChanged(nameof(DetailTitle));
        OnPropertyChanged(nameof(DetailAuthor));
        OnPropertyChanged(nameof(DetailPublisher));
        OnPropertyChanged(nameof(DetailYear));
        OnPropertyChanged(nameof(DetailPages));
        OnPropertyChanged(nameof(DetailIsbn));
        OnPropertyChanged(nameof(DetailCoverUrl));

        // Verifica se já está na biblioteca
        if (value is not null)
            CheckIfInLibraryCommand.Execute(null);
    }

    [RelayCommand]
    private async Task CheckIfInLibraryAsync()
    {
        if (BookDto is null) return;
        IsInLibrary = await _libraryService.IsBookInLibraryAsync(BookDto.DisplayKey);
    }

    [RelayCommand]
    private async Task AddToLibraryAsync()
    {
        if (BookDto is null) return;

        try
        {
            await _libraryService.AddBookToLibraryAsync(BookDto);
            IsInLibrary = true;
            await Shell.Current.DisplayAlert("Sucesso", $"\"{BookDto.DisplayTitle}\" foi adicionado à sua biblioteca!", "OK");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[BookDetailsVM] Erro: {ex.Message}");
            await Shell.Current.DisplayAlert("Erro", "Não foi possível adicionar o livro.", "OK");
        }
    }

    [RelayCommand]
    private async Task GoBackAsync()
    {
        await Shell.Current.GoToAsync("..");
    }
}
