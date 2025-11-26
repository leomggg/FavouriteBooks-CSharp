using FavouriteBooks.MVVM.Model;
using System.Collections.ObjectModel;

namespace FavouriteBooks.MVVM.ViewModel
{
    class LibroViewModel
    {
        public ObservableCollection<Libro> Libros { get; set; }
        public LibroViewModel()
        {
            Libros = new ObservableCollection<Libro>()
            {
                new Libro() { Titulo="Manifiesto Comunista", Autor="Karl Marx", PaginasTotal=417, PaginasLeidas=150 },
                new Libro() {Titulo="Don Quijote de la Mancha", Autor="Miguel de Cervantes", PaginasTotal=863, PaginasLeidas=300 },
                new Libro() { Titulo="El libro rojo", Autor="Mao", PaginasTotal=576, PaginasLeidas=200 },
                new Libro() { Titulo = "La metamorfosis", Autor = "Franz Kafka", PaginasTotal = 348, PaginasLeidas = 120 },
                new Libro() { Titulo = "Rebelión en la granja", Autor = "George Orwell", PaginasTotal = 432, PaginasLeidas = 180 }
            };
        }

        public void AgregarLibro(Libro nuevoLibro)
        {
            Libros.Add(nuevoLibro);
        }

    }
}
