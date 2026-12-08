using System;

namespace Lab4Music.Services
{
    public interface IPlayerSettings
    {
        int Volume { get; set; }
        string RepeatMode { get; set; }
    }

    public class PlayerSettings : IPlayerSettings
    {
        private static PlayerSettings _instance;
        private static readonly object _lock = new object();

        public int Volume { get; set; } = 50;
        public string RepeatMode { get; set; } = "None";

        private PlayerSettings() { }

        public static PlayerSettings Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new PlayerSettings();
                    }
                    return _instance;
                }
            }
        }
    }
}
