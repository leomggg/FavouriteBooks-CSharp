namespace FavouriteBooks.MVVM.Model
{
    class Libro
    {
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public int PaginasTotal { get; set; }
        public int PaginasLeidas { get; set; }
        
        public double Progreso
        {
            get
            {
                if (PaginasTotal == 0) return 0;
                return (double)PaginasLeidas / PaginasTotal * 100;
            }
        }
    }
}
