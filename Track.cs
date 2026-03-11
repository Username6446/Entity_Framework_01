namespace Project4_Music
{
    class Track
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public TimeSpan Duration { get; set; }

        //

        public Album Album { get; set; }

        public int AlbumId { get; set; }

        public ICollection<PlayList> PlayLists { get; set; }
    }
}
