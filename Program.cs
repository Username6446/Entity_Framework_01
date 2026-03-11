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

                Console.WriteLine("\n" + new string('=', 50) + "\n");

                //2.Відображення ТОП - 3 треків та альбомів по рейтингу
                //3.Пошук трека по частині імені або уривку із текста

                var ex2_1 = db.Tracks.OrderByDescending(a => a.Rating).Take(3).ToList();
                var ex2_2 = db.Albums.OrderByDescending(a => a.Rating).Take(3).ToList();
                string part = "Together";
                var ex3 = db.Tracks.Where(a => a.Name.Contains(part) || a.Text.Contains(part)).ToList();

                foreach (var t in ex2_1)
                {
                    Console.WriteLine($"{t.Name} with rate : {t.Rating}");
                }
                Console.WriteLine();
                foreach (var a in ex2_2)
                {
                    Console.WriteLine($"{a.Name} with rate : {a.Rating}");
                }
                Console.WriteLine();
                foreach (var t in ex3)
                {
                    Console.WriteLine($"{t.Name} contains: {part} in name or text");
                }
                ;
                


            }

        }
    }
}
