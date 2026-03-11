using System.ComponentModel.DataAnnotations;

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
        public int Rating { get; set; }
        public int CountOfListining { get; set; }
        [Required]
        public string Text { get; set; }
        public ICollection<PlayList> PlayLists { get; set; }
    }
}
