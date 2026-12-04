// Convert a collection of Markdown strings to individual PNG files using parallel processing.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        try
        {
            var markdowns = new List<string>
            {
                "# First Title\nThis is the first markdown content.",
                "# Second Title\nThis is the second markdown content."
            };

            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
            Directory.CreateDirectory(outputDir);

            Parallel.For(0, markdowns.Count, i =>
            {
                string markdown = markdowns[i];
                using (var mdStream = new MemoryStream(Encoding.UTF8.GetBytes(markdown)))
                {
                    var document = Aspose.Html.Converters.Converter.ConvertMarkdown(mdStream, "about:blank");
                    var options = new Aspose.Html.Saving.ImageSaveOptions();
                    string outputPath = Path.Combine(outputDir, $"markdown_{i + 1}.png");
                    Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
                }
            });

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}