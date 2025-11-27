using FavouriteBooks.MVVM.View;

namespace FavouriteBooks
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new NavigationPage(new LibroView()));
        }
    }
}