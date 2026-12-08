using System;
using Lab4Music.Models;

namespace Lab4Music.Patterns
{
    public class TrackBuilder
    {
        private int _number;
        private string _title;
        private string _artist;
        private int _duration = 180;

        public TrackBuilder SetNumber(int number) { _number = number; return this; }
        public TrackBuilder SetTitle(string title) { _title = title; return this; }
        public TrackBuilder SetArtist(string artist) { _artist = artist; return this; }
        public TrackBuilder SetDuration(int duration) { _duration = duration; return this; }

        public Track Build()
        {
            if (_number <= 0) throw new InvalidOperationException("Номер обязателен.");
            if (string.IsNullOrWhiteSpace(_title)) throw new InvalidOperationException("Название обязательно.");
            if (string.IsNullOrWhiteSpace(_artist)) throw new InvalidOperationException("Исполнитель обязателен.");
            return new Track(_number, _title, _artist, _duration);
        }
    }
}
