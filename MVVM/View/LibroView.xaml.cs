using FavouriteBooks.MVVM.ViewModel;

namespace FavouriteBooks.MVVM.View;

public partial class LibroView : ContentPage
{
    LibroViewModel instancia;
    public LibroView()
    {
        InitializeComponent();
        instancia = new LibroViewModel();
        BindingContext = instancia;
    }

    public void NextPag(object sender, EventArgs e)
    {
        Navigation.PushAsync(new DetallesView(instancia));
    }
}