using System;
namespace Lab4Music.Models
{
    public abstract class MediaItem
    {
        protected int _number;
        protected string _title;
        protected int _playCount;

        protected MediaItem(int number, string title)
        {
            if (number <= 0) throw new ArgumentException("Номер должен быть положительным.");
            if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Название не может быть пустым.");
            _number = number;
            _title = title.Trim();
        }

        public int Number => _number;
        public string Title => _title;
        public int PlayCount => _playCount;

        public void Play(int times)
        {
            if (times <= 0) throw new ArgumentException("Количество прослушиваний должно быть > 0.");
            _playCount += times;
        }
        public void Play() => Play(1);

        public abstract string GetDetails();
        public override string ToString() => $"[{_number}] {_title} (прослушиваний: {_playCount}) - {GetDetails()}";
    }
}
