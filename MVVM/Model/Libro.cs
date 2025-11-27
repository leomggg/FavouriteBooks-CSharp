namespace FavouriteBooks.MVVM.Model
{
    public class Libro
    {
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public int PaginasTotal { get; set; }
        public int PaginasLeidas { get; set; }
        
        public double Progreso
        {
            get => PaginasTotal > 0 ? (double)PaginasLeidas / PaginasTotal : 0;
        }

        public string PorcentajeLeido
        {
            get => ((double)Progreso * 100).ToString() + "%";
        }
    }
}
