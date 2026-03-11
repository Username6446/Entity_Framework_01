namespace Project4_Music
{
    class Artist
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        //
        public Country Country { get; set; }
        public int CountryId { get; set; }
        //
        public ICollection<Album> Albums { get; set; }

    }
}
