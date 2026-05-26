namespace MovieLibrary.Models
{
    public class Film
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int Year { get; set; }
        public double Rating { get; set; }
        
        // Foreign key - relation to the GENRES table
        public int GenreId { get; set; }
    }
}