
using System;
using System.Collections.Generic;

namespace MediaStudio.Module3.Composite
{
    public class Layer : ITimelineItem
    {
        private readonly List<ITimelineItem> _items = new();

        public string Name { get; }

        public IReadOnlyList<ITimelineItem> Children => _items;

        public Layer(string name)
        {
            Name = name;
        }

        public void Add(ITimelineItem item)
        {
            _items.Add(item);
        }

        public void Remove(ITimelineItem item)
        {
            _items.Remove(item);
        }

        public void Display(int depth = 0)
        {
            Console.WriteLine(
                $"{new string(' ', depth * 2)}Layer: {Name}");

            foreach (var item in _items)
            {
                item.Display(depth + 1);
            }
        }
    }
}

