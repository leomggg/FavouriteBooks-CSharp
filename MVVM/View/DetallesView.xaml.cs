using FavouriteBooks.MVVM.Model;
using FavouriteBooks.MVVM.ViewModel;

namespace FavouriteBooks.MVVM.View;

public partial class DetallesView : ContentPage
{
	LibroViewModel vm;
	public DetallesView(LibroViewModel viewmodel)
	{
		InitializeComponent();
		vm = viewmodel;
		BindingContext = vm;
	}

	public void Buscar(object sender, EventArgs e)
	{
        string tituloBuscar = textoBuscar.Text;
		
		Libro libroEncontrado = vm.LibroBuscado(tituloBuscar);

		textoLibroBuscado.Text = libroEncontrado.Titulo;
	}
}