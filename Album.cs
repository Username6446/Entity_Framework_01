namespace Project4_Music
{
    class Album
    {
        public int Id { get; set; }
        public string  Name { get; set; }
        public DateTime ReleaseDate { get; set; }

        public int Rating { get; set; }
        //
        public Artist Artist { get; set; }
        public int ArtistId { get; set; }

        public Genre Genre { get; set; }
        public int GenreId { get; set; }

        public ICollection<Track> Tracks { get; set; }

    }

}
