namespace zad1.ViewModels.Song
{
    public class SongIndexViewModel
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public int ReleaseYear { get; set; }
        public string ArtistName { get; set; }
        public string PlaylistName { get; set; }
        public List<string> Songs { get; set; } = new List<string>();
    }
}
