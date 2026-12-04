// Implement parallel HTML to GIF conversion using Parallel.ForEach and Converter.ConvertHTML for improved performance.

using System;
using System.IO;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = "InputHtml";
            string outputFolder = "OutputGif";

            Directory.CreateDirectory(inputFolder);
            Directory.CreateDirectory(outputFolder);

            // Create a sample HTML file if the input folder is empty
            if (Directory.GetFiles(inputFolder, "*.html").Length == 0)
            {
                string samplePath = Path.Combine(inputFolder, "sample.html");
                File.WriteAllText(samplePath, "<html><body><h1>Hello World</h1></body></html>");
            }

            string[] htmlFiles = Directory.GetFiles(inputFolder, "*.html");

            Parallel.ForEach(htmlFiles, htmlPath =>
            {
                try
                {
                    using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath))
                    {
                        Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
                        string outputPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(htmlPath) + ".gif");
                        Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing '{htmlPath}': {ex.Message}");
                }
            });

            Console.WriteLine("HTML to GIF conversion completed.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Fatal error: {ex.Message}");
        }
    }
}