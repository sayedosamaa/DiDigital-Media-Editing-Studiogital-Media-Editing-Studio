using MediaStudio.Module2.Importers;

var factory = new ImporterFactory();

// Make a real text file to test with.
var textPath = Path.Combine(Path.GetTempPath(), "test-text.txt");
File.WriteAllText(textPath,
    "Media Studio Test\nThis is a real text file.\nTesting Text Importer.");

Console.WriteLine("Module 2 tester.");
Console.WriteLine($"A sample text file was created for you: {textPath}");
Console.WriteLine("Type a full file path, or press Enter to quit. (You can drag a file into this window.)");
Console.WriteLine();

while (true)
{
    Console.Write("File path> ");
    var input = Console.ReadLine()?.Trim().Trim('"');

    if (string.IsNullOrWhiteSpace(input))
        break;

    try
    {
        var asset = factory.ImportFile(input);
        var meta = asset.Metadata;

        Console.WriteLine($"  PASSED  {asset.Type}: {asset.Name}");
        Console.WriteLine($"  Format:   {meta.Format}");
        Console.WriteLine($"  Size:     {meta.SizeBytes} bytes");
        Console.WriteLine($"  Width x Height: {(meta.Width?.ToString() ?? "-")} x {(meta.Height?.ToString() ?? "-")}");
        Console.WriteLine($"  Duration: {(meta.Duration?.ToString() ?? "none")}");
        Console.WriteLine($"  Describe: {asset.Describe()}");

        foreach (var item in meta.Details)
            Console.WriteLine($"    {item.Key} = {item.Value}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"  FAILED ({ex.GetType().Name}): {ex.Message}");
    }

    Console.WriteLine();
}