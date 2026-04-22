namespace MyLibrary2
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(Views.BookDetailsPage), typeof(Views.BookDetailsPage));
        }
    }
}
