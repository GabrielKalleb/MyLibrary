using Android.App;
using Android.Content.PM;
using Android.OS;

namespace MyLibrary2
{
    [Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
    public class MainActivity : MauiAppCompatActivity
    {
        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            // Altera a cor da barra de navegação inferior do Android
            // Coloquei a mesma cor cinza escuro que você está usando no modo dark (#212121 ou #121212)
            Window.SetNavigationBarColor(Android.Graphics.Color.ParseColor("#212121"));
        }
    }
}
