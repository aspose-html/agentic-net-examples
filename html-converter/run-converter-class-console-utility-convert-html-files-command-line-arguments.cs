// Run the Converter class in a console utility to convert HTML files supplied via command‑line arguments.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Determine input HTML files
            string[] inputPaths;
            if (args != null && args.Length > 0)
            {
                inputPaths = args;
            }
            else
            {
                // Create a minimal sample HTML file if none provided
                string samplePath = "sample.html";
                if (!File.Exists(samplePath))
                {
                    File.WriteAllText(samplePath, "<!DOCTYPE html><html><body><h1>Hello World</h1></body></html>");
                }
                inputPaths = new string[] { samplePath };
            }

            // Output folder for converted images
            string outputFolder = "output";
            System.IO.Directory.CreateDirectory(outputFolder);

            foreach (string htmlPath in inputPaths)
            {
                if (!File.Exists(htmlPath))
                {
                    Console.Error.WriteLine($"Input file not found: {htmlPath}");
                    continue;
                }

                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath))
                {
                    Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                    string outputPath = System.IO.Path.Combine(outputFolder, System.IO.Path.GetFileNameWithoutExtension(htmlPath) + ".jpg");
                    Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
                    Console.WriteLine($"Converted '{htmlPath}' to '{outputPath}'.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}