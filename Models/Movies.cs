namespace backend.Models
{
    public class Movie
    {
        public string Id { get; set; } = default!;
        public string Title { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string PosterUrl { get; set; } = default!;
        public string Category { get; set; } = default!;

        // Extra fields for richer details
        public string Genre { get; set; } = default!;
        public int ReleaseYear { get; set; }
        public double Rating { get; set; }
    }
}