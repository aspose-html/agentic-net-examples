// Convert HTML to JPEG using a temporary directory for output and clean up the directory afterwards.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Create temporary input and output directories
            string inputDir = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "AsposeHtmlInput_" + System.Guid.NewGuid().ToString("N"));
            System.IO.Directory.CreateDirectory(inputDir);
            string outputDir = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "AsposeHtmlOutput_" + System.Guid.NewGuid().ToString("N"));
            System.IO.Directory.CreateDirectory(outputDir);

            // Create a sample HTML file in the input directory
            string sampleHtmlPath = System.IO.Path.Combine(inputDir, "sample.html");
            System.IO.File.WriteAllText(sampleHtmlPath, "<!DOCTYPE html><html><body><h1>Convert HTML to JPEG</h1></body></html>");

            // Convert each HTML file to JPEG
            foreach (string htmlPath in System.IO.Directory.GetFiles(inputDir, "*.html"))
            {
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath))
                {
                    Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                    string outputPath = System.IO.Path.Combine(outputDir, System.IO.Path.GetFileNameWithoutExtension(htmlPath) + ".jpg");
                    Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
                    System.Console.WriteLine($"Converted '{htmlPath}' to '{outputPath}'.");
                }
            }

            // Clean up temporary directories
            System.IO.Directory.Delete(inputDir, true);
            System.IO.Directory.Delete(outputDir, true);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}