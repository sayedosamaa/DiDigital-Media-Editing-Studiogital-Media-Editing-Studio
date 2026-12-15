namespace MediaStudio.Module3.Flyweight
{
    public class ClipStyle
    {
        public string Format { get; }
        public string Resolution { get; }

        public ClipStyle(string format, string resolution)
        {
            Format = format;
            Resolution = resolution;
        }

        public void Display()
        {
            Console.WriteLine($"Format: {Format}, Resolution: {Resolution}");
        }
    }
}
