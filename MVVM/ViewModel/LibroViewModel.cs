using FavouriteBooks.MVVM.Model;
using System.Collections.ObjectModel;

namespace FavouriteBooks.MVVM.ViewModel
{
    public class LibroViewModel
    {
        public ObservableCollection<Libro> Libros { get; set; }
        public LibroViewModel()
        {
            Libros = new ObservableCollection<Libro>()
            {
                new Libro() { Titulo="Manifiesto Comunista", Autor="Karl Marx", PaginasTotal=417, PaginasLeidas=417 },
                new Libro() { Titulo="Don Quijote de la Mancha", Autor="Miguel de Cervantes", PaginasTotal=863, PaginasLeidas=300 },
                new Libro() { Titulo="El libro rojo", Autor="Mao", PaginasTotal=576, PaginasLeidas=200 },
                new Libro() { Titulo = "La metamorfosis", Autor = "Franz Kafka", PaginasTotal = 348, PaginasLeidas = 120 },
                new Libro() { Titulo = "Rebelión en la granja", Autor = "George Orwell", PaginasTotal = 432, PaginasLeidas = 180 }
            };
        }

        public void AgregarLibro(Libro nuevoLibro)
        {
            if (nuevoLibro == null) return;

            foreach (var libro in Libros)
            {
                if (libro.Titulo == nuevoLibro.Titulo) return;
            }

            Libros.Add(nuevoLibro);
        }

        public Libro LibroBuscado(string titulo)
        {
            Libro libroBuscado = new Libro {Titulo=titulo};
            
            //REVISAR
            if (Libros.Contains(libroBuscado))
            {
                foreach (var libro in Libros)
                {
                    if (libro.Titulo == titulo)
                    {
                        return libro;
                    }
                }
            }
            return libroBuscado;
        }

        public void ActualizarLibro(Libro libroExistente, int paginasLeidas)
        {
            libroExistente.PaginasLeidas = paginasLeidas;
        }

    }
}
