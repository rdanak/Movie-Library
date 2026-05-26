namespace MovieLibrary.Models
{
    public class WatchlistItem
    {
        public int Id { get; set; }
        
        // Foreign keys
        public int UserId { get; set; }
        public int FilmId { get; set; }

        public User User { get; set; }
        public Film Film { get; set; }
    }
}