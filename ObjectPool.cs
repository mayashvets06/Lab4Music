using System.Collections.Generic;

namespace Lab4Music.Patterns
{
    // Пул для переиспользования объектов
    public class ReportObject
    {
        public string Data { get; set; }
        public void Reset() { Data = string.Empty; }
    }

    public class ReportPool
    {
        private readonly Stack<ReportObject> _pool = new Stack<ReportObject>();

        public ReportObject Get()
        {
            if (_pool.Count > 0) return _pool.Pop();
            return new ReportObject();
        }

        public void Return(ReportObject item)
        {
            item.Reset(); // Очистка перед возвратом
            _pool.Push(item);
        }
    }
}
