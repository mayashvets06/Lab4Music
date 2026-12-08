using System.Collections.Generic;
using Lab4Music.Models;

namespace Lab4Music.Patterns
{
    public class PlaylistPrototype
    {
        public string Name { get; set; }
        public List<MediaItem> Items { get; set; } = new List<MediaItem>();

        // Поверхностная копия (для ссылочных типов копируется только ссылка)
        public PlaylistPrototype ShallowCopy()
        {
            return (PlaylistPrototype)this.MemberwiseClone();
        }

        // Глубокая копия (создаем новый список)
        public PlaylistPrototype DeepCopy()
        {
            var copy = (PlaylistPrototype)this.MemberwiseClone();
            copy.Items = new List<MediaItem>(this.Items);
            return copy;
        }
    }
}
