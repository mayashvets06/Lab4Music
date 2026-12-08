using System;
using System.Collections.Generic;
using Lab4Music.Models;

namespace Lab4Music.Patterns
{
    public interface IMediaItemFactory
    {
        MediaItem Create(string type, int number, string title);
    }

    public class MediaItemFactory : IMediaItemFactory
    {
        private readonly Dictionary<string, Func<int, string, MediaItem>> _registry;

        public MediaItemFactory()
        {
            _registry = new Dictionary<string, Func<int, string, MediaItem>>(StringComparer.OrdinalIgnoreCase)
            {
                { "track", (n, t) => new Track(n, t, "Unknown", 180) },
                { "podcast", (n, t) => new Podcast(n, t, 10) },
                { "audiobook", (n, t) => new Audiobook(n, t) },
                { "radio", (n, t) => new RadioStream(n, t, "http://default") }
            };
        }

        public MediaItem Create(string type, int number, string title)
        {
            if (!_registry.TryGetValue(type, out var creator))
                throw new ArgumentException($"Неизвестный тип: {type}");
            return creator(number, title);
        }
    }
}
