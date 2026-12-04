// Convert multiple website URLs in batch mode, storing each result in separate HTML files.

using System;
using System.IO;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
            Directory.CreateDirectory(outputDir);

            string[] inputs = new string[]
            {
                "https://example.com",
                "https://example.org"
            };

            for (int i = 0; i < inputs.Length; i++)
            {
                string url = inputs[i];
                HTMLDocument document = new HTMLDocument(url);
                string fileName = $"page_{i + 1}.html";
                string outputPath = Path.Combine(outputDir, fileName);
                document.Save(outputPath);
                document.Dispose();
                Console.WriteLine($"Saved {url} to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}