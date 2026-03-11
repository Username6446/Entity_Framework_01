namespace Project4_Music
{

    class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public ICollection<PlayList> PlayLists { get; set; }

    }
}
