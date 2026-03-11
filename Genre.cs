namespace Project4_Music
{
    class Genre
    { 
        public int Id { get; set; }
        public string Name { get; set; }
        public ICollection<Album> Albums { get; set; }
    }
}
