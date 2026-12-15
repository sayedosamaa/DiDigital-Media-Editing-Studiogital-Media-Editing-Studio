using System.Collections.Generic;

namespace MediaStudio.Module3.Flyweight
{
    public class ClipStyleFactory
    {
        private readonly Dictionary<string, ClipStyle> _styles = new();

        public ClipStyle GetStyle(string format, string resolution)
        {
            string key = $"{format}_{resolution}";

            if (!_styles.ContainsKey(key))
            {
                _styles[key] = new ClipStyle(format, resolution);
            }

            return _styles[key];
        }
    }
}