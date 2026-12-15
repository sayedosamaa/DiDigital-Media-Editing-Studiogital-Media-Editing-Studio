
using MediaStudio.Module2.Importers;

var factory = new ImporterFactory();

var textPath = @"C:\Users\aya\OneDrive\Documents\test-text.txt";

File.WriteAllText(
    textPath,
    "Media Studio Test\nThis is a real text file.\nTesting Text Importer."
);

Console.WriteLine("===== REAL TEXT METADATA TEST =====");

try
{
    var text = factory.ImportFile(textPath);

    Console.WriteLine("PASSED: Real text imported successfully.");
    Console.WriteLine($"Name: {text.Name}");
    Console.WriteLine($"Type: {text.Type}");
    Console.WriteLine($"Format: {text.Metadata.Format}");
    Console.WriteLine($"Size: {text.Metadata.SizeBytes} bytes");
    Console.WriteLine($"Description: {text.Describe()}");
}
catch (Exception ex)
{
    Console.WriteLine($"FAILED: {ex.GetType().Name}");
    Console.WriteLine(ex.Message);
}
