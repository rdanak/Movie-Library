namespace MovieLibrary.Models
{
    public class Rating
    {
        public int Id { get; set; }
        public int Score { get; set; }
        public string Comment { get; set; }
        
        // Foreign keys
        public int FilmId { get; set; }
        public int UserId { get; set; }
    }
}