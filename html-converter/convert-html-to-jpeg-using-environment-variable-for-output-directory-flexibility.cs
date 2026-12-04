// Convert HTML to JPEG using an environment variable to define the output directory for flexibility.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input folder (hard‑coded for the example)
            string inputFolder = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "InputHtml");
            System.IO.Directory.CreateDirectory(inputFolder);

            // Create a minimal sample HTML file if none exist
            string sampleHtmlPath = System.IO.Path.Combine(inputFolder, "sample.html");
            if (!System.IO.File.Exists(sampleHtmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose!</h1></body></html>";
                System.IO.File.WriteAllText(sampleHtmlPath, sampleHtml);
            }

            // Get output directory from environment variable; fallback to a default path
            string outputFolder = System.Environment.GetEnvironmentVariable("HTML_OUTPUT_DIR");
            if (string.IsNullOrEmpty(outputFolder))
            {
                outputFolder = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "OutputImages");
            }
            System.IO.Directory.CreateDirectory(outputFolder);

            // Convert each HTML file in the input folder to JPEG
            foreach (string htmlPath in System.IO.Directory.GetFiles(inputFolder, "*.html"))
            {
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath))
                {
                    Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                    string outputPath = System.IO.Path.Combine(outputFolder, System.IO.Path.GetFileNameWithoutExtension(htmlPath) + ".jpg");
                    Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
                }
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}