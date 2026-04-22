using System.Globalization;
using MyLibrary2.Services;

namespace MyLibrary2.Helpers;

/// <summary>
/// Converte o CoverId (int?) da OpenLibrary em uma URL de capa.
/// Usado no XAML para exibir imagens de capa dos livros.
/// </summary>
public class CoverIdToUrlConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is int coverId && coverId > 0)
        {
            return OpenLibraryApiService.GetCoverUrl(coverId, "M");
        }

        // Retorna null — o Border com BackgroundColor servirá como placeholder
        return null;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Converte uma List<string> de nomes de autores em uma string formatada.
/// Ex: ["J.R.R. Tolkien", "Christopher Tolkien"] → "J.R.R. Tolkien, Christopher Tolkien"
/// </summary>
public class AuthorListConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is List<string> authors && authors.Count > 0)
        {
            return string.Join(", ", authors);
        }

        return "Autor desconhecido";
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Inverte um valor booleano. Útil para alternar visibilidade no XAML.
/// Ex: IsInLibrary = true → IsVisible = false (esconde o botão "Adicionar").
/// </summary>
public class InvertBoolConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool b)
            return !b;
        return false;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

