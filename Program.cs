using Microsoft.EntityFrameworkCore;
using System.Text;

namespace Project4_Music
{
    internal partial class Program
    {
        static void Main(string[] args)
        {

            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            using (var db = new MusicDb())
            {
                Console.WriteLine("БІБЛІОТЕКА");
                Console.WriteLine();

                var artists = db.Artists
                    .Include(a => a.Country)
                    .Include(a => a.Albums)
                        .ThenInclude(al => al.Tracks)
                    .ToList();

                foreach (var artist in artists)
                {
                    Console.WriteLine($"Виконавець: {artist.FirstName} {artist.LastName} ({artist.Country?.Name})");

                    foreach (var album in artist.Albums)
                    {
                        Console.WriteLine($"  Альбом: {album.Name} [{album.ReleaseDate.Year}]");

                        foreach (var track in album.Tracks)
                        {
                            Console.WriteLine($"     Трек: {track.Name} ({track.Duration:mm\\:ss})");
                        }
                    }
                    Console.WriteLine();
                }

                Console.WriteLine("ПЛЕЙЛІСТИ ТА КАТЕГОРІЇ");
                Console.WriteLine();

                var playlists = db.PlayLists
                    .Include(p => p.Categorys)
                    .ToList();

                foreach (var pl in playlists)
                {
                    Console.WriteLine($"Плейліст: {pl.Name}");

                    var categories = string.Join(", ", pl.Categorys.Select(c => c.Name));
                    Console.WriteLine($"Категорії: {(string.IsNullOrEmpty(categories) ? "немає" : categories)}");
                    Console.WriteLine(new string('-', 30));
                }
            }
        }
    }
}
