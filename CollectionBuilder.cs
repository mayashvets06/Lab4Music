using System;

namespace Lab4Music.Patterns
{
    public class CollectionConfig
    {
        public string Title { get; }
        public string GenreFilter { get; }
        public int MaxDuration { get; }
        public string SortOrder { get; }
        public string Author { get; }

        public CollectionConfig(string title, string genreFilter, int maxDuration, string sortOrder, string author)
        {
            Title = title;
            GenreFilter = genreFilter;
            MaxDuration = maxDuration;
            SortOrder = sortOrder;
            Author = author;
        }
    }

    public class CollectionBuilder
    {
        private string _title;
        private string _genreFilter = "All";
        private int _maxDuration = 3600;
        private string _sortOrder = "Asc";
        private string _author = "System";

        public CollectionBuilder SetTitle(string title) { _title = title; return this; }
        public CollectionBuilder SetGenre(string genre) { _genreFilter = genre; return this; }
        public CollectionBuilder SetMaxDuration(int max) { _maxDuration = max; return this; }
        public CollectionBuilder SetOrder(string order) { _sortOrder = order; return this; }
        public CollectionBuilder SetAuthor(string author) { _author = author; return this; }

        public CollectionConfig Build()
        {
            if (string.IsNullOrWhiteSpace(_title)) throw new InvalidOperationException("Подборка без названия не создается.");
            if (_maxDuration <= 0) throw new InvalidOperationException("Ограничение длительности должно быть > 0.");

            return new CollectionConfig(_title, _genreFilter, _maxDuration, _sortOrder, _author);
        }
    }
}
