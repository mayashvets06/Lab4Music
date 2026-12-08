using System;
using Lab4Music.Models;
using Lab4Music.Services;
using Lab4Music.Patterns;

namespace Lab4Music
{
    internal static class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Точка сборки 
            var playlist = new Playlist("Мой плейлист", PlayerSettings.Instance);
            var factory = new MediaItemFactory();

            // Используем фабрику
            var track = factory.Create("track", 1, "Song");
            playlist.Add(track);

            // Используем строитель
            var builtTrack = new TrackBuilder()
                .SetNumber(2).SetTitle("Built Song").SetArtist("Cool Artist").Build();
            playlist.Add(builtTrack);

            // Используем прототип
            var template = new PlaylistPrototype { Name = "Шаблон" };
            template.Items.Add(track);
            var deepCopy = template.DeepCopy();
            deepCopy.Name = "Копия";

            Console.WriteLine("Проект ЛР4 успешно собран!");
        }
    }
}
