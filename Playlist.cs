using System;
using System.Collections.Generic;
using System.Linq;
using Lab4Music.Models;

namespace Lab4Music.Services
{
    public class Playlist
    {
        private readonly List<MediaItem> _items = new List<MediaItem>();
        private readonly IPlayerSettings _settings;

        private MediaItem _currentItem;
        public ISelectionRule SelectionRule { get; set; }

        public string Name { get; }

        public Playlist(string name, IPlayerSettings settings)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Имя пустое.");
            Name = name;
            _settings = settings;
        }

        // С проверкой на дубликат
        public void Add(MediaItem item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            if (_items.Any(x => x.Number == item.Number)) throw new InvalidOperationException("Элемент с таким номером уже есть.");
            _items.Add(item);
        }

        public bool Remove(int number)
        {
            var item = _items.FirstOrDefault(x => x.Number == number);
            if (item != null) { _items.Remove(item); return true; }
            return false;
        }

        public MediaItem FindByNumber(int number)
        {
            return _items.FirstOrDefault(x => x.Number == number);
        }

        public MediaItem Next()
        {
            if (SelectionRule == null) return _items.FirstOrDefault();
            _currentItem = SelectionRule.SelectNext(_items, _currentItem);
            return _currentItem;
        }

        public void PlayCurrent(int times = 1)
        {
            if (_currentItem == null) throw new InvalidOperationException("Сначала выберите элемент.");
            _currentItem.Play(times);
        }

        public int TotalDurationSeconds()
        {
            int sum = 0;
            foreach (var item in _items)
            {
                if (item is Track track) sum += track.Duration.TotalSeconds;
            }
            return sum;
        }

        public MediaItem MostPlayed()
        {
            if (_items.Count == 0) return null;
            MediaItem best = _items[0];
            foreach (var item in _items)
            {
                if (item.PlayCount > best.PlayCount) best = item;
            }
            return best;
        }

        public List<MediaItem> SortedByPlayCountDesc()
        {
            return _items.OrderByDescending(x => x.PlayCount).ToList();
        }

        public void PrintAll()
        {
            Console.WriteLine($"\n=== Плейлист: {Name} ===");
            if (_items.Count == 0) Console.WriteLine("(пусто)");
            foreach (var item in _items) Console.WriteLine(item.ToString());
        }
    }
}
