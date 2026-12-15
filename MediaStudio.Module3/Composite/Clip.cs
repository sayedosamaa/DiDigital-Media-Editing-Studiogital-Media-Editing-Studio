
namespace MediaStudio.Module3.Composite
{
    public class Clip : ITimelineItem
    {
        public string Name { get; }

        public Clip(string name)
        {
            Name = name;
        }

        public void Display(int depth = 0)
        {
            Console.WriteLine(
                $"{new string(' ', depth * 2)}Clip: {Name}");
        }
    }
}
