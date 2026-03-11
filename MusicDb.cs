using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project4_Music
{
    internal class MusicDb : DbContext
    {
        public DbSet<Artist> Artists { get; set; }
        public DbSet<Album> Albums { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<PlayList> PlayLists { get; set; }
        public DbSet<Track> Tracks { get; set; }
        public MusicDb()
        {
            //this.Database.EnsureDeleted();
            //this.Database.EnsureCreated();
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer(@"Data Source=DESKTOP-2CGGN7L\SQLEXPRESS;Initial Catalog=MusicDb;Integrated Security=True;Connect Timeout=5;Encrypt=False;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Country>().HasData(new Country[]
            {
                new Country { Id = 1, Name = "Ukraine" },
                new Country { Id = 2, Name = "USA" },
                new Country { Id = 3, Name = "United Kingdom" }
            });

            modelBuilder.Entity<Genre>().HasData(new Genre[]
            {
                new Genre { Id = 1, Name = "Rock" },
                new Genre { Id = 2, Name = "Jazz" },
                new Genre { Id = 3, Name = "Pop" },
                new Genre { Id = 4, Name = "Lo-Fi" }
            });

            modelBuilder.Entity<Category>().HasData(new Category[]
            {
                new Category { Id = 1, Name = "Chill" },
                new Category { Id = 2, Name = "Workout" },
                new Category { Id = 3, Name = "Party" }
            });

            modelBuilder.Entity<Artist>().HasData(new Artist[]
            {
                new Artist { Id = 1, FirstName = "Okean", LastName = "Elzy", CountryId = 1 },
                new Artist { Id = 2, FirstName = "Linkin", LastName = "Park", CountryId = 2 },
                new Artist { Id = 3, FirstName = "The", LastName = "Beatles", CountryId = 3 }
            });

            modelBuilder.Entity<Album>().HasData(new Album[]
            {
                new Album { Id = 1, Name = "Meteora", ReleaseDate = new DateTime(2003, 3, 25), GenreId = 1, ArtistId = 2 },
                new Album { Id = 2, Name = "Abbey Road", ReleaseDate = new DateTime(1969, 9, 26), GenreId = 1, ArtistId = 3 }
            });

            modelBuilder.Entity<Track>().HasData(new Track[]
{
                new Track { Id = 1, Name = "Numb", Duration = new TimeSpan(0, 3, 07), AlbumId = 1, Rating = 5, CountOfListining = 150, Text = "I'm tired of being what you want me to be..." },
                new Track { Id = 2, Name = "Faint", Duration = new TimeSpan(0, 2, 42), AlbumId = 1, Rating = 4, CountOfListining = 85, Text = "I can't feel the way I did before..." },
                new Track { Id = 3, Name = "Come Together", Duration = new TimeSpan(0, 4, 19), AlbumId = 2, Rating = 5, CountOfListining = 300, Text = "Here come old flat top, he come grooving up slowly..." }
            });

            modelBuilder.Entity<PlayList>().HasData(new PlayList[]
            {
                new PlayList { Id = 1, Name = "My Morning Mix" },
                new PlayList { Id = 2, Name = "Gym Energy" }
            });


            modelBuilder.Entity("CategoryPlayList").HasData(
                new { CategorysId = 1, PlayListsId = 1 },
                new { CategorysId = 2, PlayListsId = 2 }  
            );

        }
    }
}
