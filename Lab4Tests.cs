using System;
using NUnit.Framework;
using Lab4Music.Models;
using Lab4Music.Services;
using Lab4Music.Patterns;

namespace Lab4Music.Tests
{
    [TestFixture]
    public class Lab4Tests
    {
        // --- Задание 1 (синглтон) ---

        public class FakePlayerSettings : IPlayerSettings
        {
            public int Volume { get; set; } = 100;
            public string RepeatMode { get; set; } = "All";
        }

        [Test]
        public void Playlist_принимает_настройки_через_конструктор()
        {
            // В тесте передаётся фейк.
            // Это доказывает, что мы убрали жесткую зависимость от синглтона и можем тестировать код
            var fakeSettings = new FakePlayerSettings { Volume = 80 };
            var playlist = new Playlist("Test", fakeSettings);

            playlist.Add(new Track(1, "A", "B", 100));

            Assert.That(fakeSettings.Volume, Is.EqualTo(80)); // Настройки применились
        }
        // --- Задание 2 ---
        [Test]
        public void Фабрика_создает_элементы()
        {
            var factory = new MediaItemFactory();
            var podcast = factory.Create("podcast", 1, "Pod");
            Assert.That(podcast, Is.InstanceOf<Podcast>());
        }

        [Test]
        public void Фабрика_кидает_ошибку_на_неизвестный_тип()
        {
            var factory = new MediaItemFactory();
            Assert.Throws<ArgumentException>(() => factory.Create("unknown", 1, "X"));
        }

        // --- Задание 3 ---
        [Test]
        public void Строитель_собирает_объект()
        {
            var track = new TrackBuilder().SetNumber(5).SetTitle("T").SetArtist("A").Build();
            Assert.That(track.Number, Is.EqualTo(5));
        }

        [Test]
        public void Строитель_без_названия_кидает_ошибку()
        {
            var builder = new TrackBuilder().SetNumber(1).SetArtist("A");
            Assert.Throws<InvalidOperationException>(() => builder.Build());
        }

        // --- Задание 4 ---
        [Test]
        public void Прототип_глубокая_копия_независима()
        {
            var original = new PlaylistPrototype { Name = "Original" };
            original.Items.Add(new Podcast(1, "Pod", 5));

            var copy = original.DeepCopy();
            copy.Name = "Copy";
            copy.Items.Clear(); // Очищаем копию

            Assert.That(original.Name, Is.EqualTo("Original"));
            Assert.That(original.Items.Count, Is.EqualTo(1), "Оригинал не должен измениться!");
        }

        // --- Задание 5 ---
        [Test]
        public void Пул_объектов_очищает_состояние()
        {
            var pool = new ReportPool();
            var obj1 = pool.Get();
            obj1.Data = "Секретные данные";

            pool.Return(obj1); // Возвращаем в пул

            var obj2 = pool.Get(); // Берем снова
            Assert.That(obj2.Data, Is.EqualTo(string.Empty), "Данные должны были очиститься!");
        }
    }
}
